// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using Ea.Data;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段集合：负责区间构建与缺口补齐、区间扩展、脏标记与落库。
    /// 所有对外方法都用同一把锁保护（与源系统一致）。
    /// </summary>
    public sealed class DigestSectionCollection
    {
        private readonly IDigestOwner owner;
        private readonly IDigestSectionStore store;
        private readonly object syncRoot = new object();
        private readonly Dictionary<DateTime, DigestSection> dictionary = new Dictionary<DateTime, DigestSection>();
        private readonly List<DigestSection> list = new List<DigestSection>();

        private DateTimeSegment range;
        private List<Edata> redundancies;
        private bool isChanged;
        private bool isClearAll;
        private bool isRedundant;
        private bool isLossing;

        /// <summary>
        /// 从状态行构建片段集合（含缺口补齐与冗余识别）
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="store"></param>
        /// <param name="initials">按起始时间升序的状态行；可为空</param>
        internal DigestSectionCollection(IDigestOwner owner, IDigestSectionStore store, IList<Edata> initials)
        {
            ArgumentValidation.CheckNull(nameof(owner), owner);
            ArgumentValidation.CheckNull(nameof(store), store);

            this.owner = owner;
            this.store = store;

            DigestPeriod period = owner.DigestPeriod;

            DateTime startingTime;
            DateTime endTime;

            if (initials == null || initials.Count == 0)
            {
                startingTime = DateTime.Now;
                endTime = DateTime.Now;
            }
            else
            {
                startingTime = initials[0].GetDateTime(store.FieldStartingTime);
                endTime = initials[initials.Count - 1].GetDateTime(store.FieldStartingTime);
            }

            // 边界值属于异常数据，不能作为区间端点
            if (DigestPeriodUtility.IsMarginal(startingTime))
            {
                startingTime = DateTime.Now;
            }

            if (DigestPeriodUtility.IsMarginal(endTime))
            {
                endTime = DateTime.Now;
            }

            if (endTime < startingTime)
            {
                DateTime temporary = startingTime;
                startingTime = endTime;
                endTime = temporary;
            }

            startingTime = DigestPeriodUtility.GetStartingTime(period, startingTime);
            endTime = DigestPeriodUtility.GetStartingTime(period, endTime);
            this.range = new DateTimeSegment(startingTime, endTime);

            int index = 0;
            DateTime current = startingTime;

            while (current <= endTime)
            {
                DigestSection section;

                if (initials != null
                    && index < initials.Count
                    && DigestPeriodUtility.GetStartingTime(
                           period, initials[index].GetDateTime(store.FieldStartingTime)) == current)
                {
                    section = new DigestSection(owner, initials[index], store);
                    index++;
                }
                else
                {
                    // 状态行缺失（人工清理、周期变更、数据回补）：必须补成 Initial，
                    // 否则这些时段永远不会被计算
                    section = new DigestSection(owner, current);
                    this.isLossing = true;
                }

                this.dictionary[current] = section;
                this.list.Add(section);
                current = DigestPeriodUtility.NextTime(period, current);
            }

            if (initials != null && index < initials.Count)
            {
                // 剩下的状态行时间已偏移或周期已变更 → 冗余
                this.redundancies = new List<Edata>();
                for (int i = index; i < initials.Count; i++)
                {
                    this.redundancies.Add(initials[i]);
                }

                this.isRedundant = true;
            }
        }

        /// <summary>
        /// 片段数量
        /// </summary>
        public int Count
        {
            get
            {
                lock (this.syncRoot)
                {
                    return this.list.Count;
                }
            }
        }

        /// <summary>
        /// 当前覆盖的区间
        /// </summary>
        public DateTimeSegment Range
        {
            get
            {
                lock (this.syncRoot)
                {
                    return this.range;
                }
            }
        }

        /// <summary>
        /// 设置某时间所在片段的状态
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="status"></param>
        public void SetStatus(DateTime dateTime, DigestSectionStatus status)
        {
            if (DigestPeriodUtility.IsMarginal(dateTime))
            {
                // 边界时间不属于任何片段，绝不能标脏
                return;
            }

            DateTime startingTime = DigestPeriodUtility.GetStartingTime(this.owner.DigestPeriod, dateTime);

            lock (this.syncRoot)
            {
                DigestSection section = this.GetOrCreateWithoutLocked(startingTime);
                section.SetStatusWithoutLocked(status);

                if (section.ChangeStatus == DigestSectionChangeStatus.Changed)
                {
                    this.isChanged = true;
                }
            }
        }

        /// <summary>
        /// 重算某时间所在的片段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="anyTime"></param>
        /// <param name="force"></param>
        /// <returns>写入目标表的行数</returns>
        public int Digest(IRunningContext runningContext, DateTime anyTime, bool force)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            DigestSection section = this.GetOrCreate(anyTime);

            lock (this.syncRoot)
            {
                // 顺序很重要：先算，再置为有效
                int affected = section.DigestWithoutLocked(runningContext, force);
                section.SetStatusWithoutLocked(DigestSectionStatus.Valid);

                if (section.ChangeStatus == DigestSectionChangeStatus.Changed)
                {
                    this.isChanged = true;
                }

                return affected;
            }
        }

        /// <summary>
        /// 取当前所有脏片段的起始时间快照
        /// </summary>
        /// <returns></returns>
        public IList<DateTime> SnapshotDirty()
        {
            List<DateTime> results = new List<DateTime>();

            lock (this.syncRoot)
            {
                foreach (DigestSection section in this.list)
                {
                    if (section.Status == DigestSectionStatus.Dirty
                        || section.Status == DigestSectionStatus.Initial)
                    {
                        results.Add(section.StartingTime);
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// 把变动的片段写入状态表。定时任务每轮调用一次。
        /// </summary>
        /// <param name="runningContext"></param>
        public void Check(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            lock (this.syncRoot)
            {
                if (!(this.isChanged || this.isClearAll || this.isRedundant || this.isLossing))
                {
                    return;
                }

                List<Edata> addings = new List<Edata>();
                List<Edata> modifies = new List<Edata>();

                foreach (DigestSection section in this.list)
                {
                    switch (section.ChangeStatus)
                    {
                        case DigestSectionChangeStatus.New:
                            addings.Add(section.CreateEdata(this.store));
                            section.ClearChangeStatus();
                            break;

                        case DigestSectionChangeStatus.Changed:
                            modifies.Add(section.CreateEdata(this.store));
                            section.ClearChangeStatus();
                            break;
                    }
                }

                if (this.isClearAll)
                {
                    this.store.DeleteAll(runningContext, this.owner.EntityName);
                }
                else if (this.isRedundant && this.redundancies != null)
                {
                    this.store.Delete(runningContext, this.redundancies);
                }

                this.store.Persist(runningContext, addings, modifies);

                this.isChanged = false;
                this.isClearAll = false;
                this.isRedundant = false;
                this.isLossing = false;
                this.redundancies = null;
            }
        }

        /// <summary>
        /// 取（必要时创建）指定起点时间的片段
        /// </summary>
        /// <param name="anyTime"></param>
        /// <returns></returns>
        private DigestSection GetOrCreate(DateTime anyTime)
        {
            if (DigestPeriodUtility.IsMarginal(anyTime))
            {
                throw new ConfluenceException(
                    $"摘要表“{this.owner.EntityName}”收到了边界时间 {anyTime}，不属于任何片段。");
            }

            DateTime startingTime = DigestPeriodUtility.GetStartingTime(this.owner.DigestPeriod, anyTime);

            lock (this.syncRoot)
            {
                return this.GetOrCreateWithoutLocked(startingTime);
            }
        }

        /// <summary>
        /// 取（必要时创建并扩展区间）片段；调用方必须已持锁。
        /// 数据补录到过去的时段时，区间必须自动往前扩展，否则脏标记会被静默丢弃。
        /// </summary>
        /// <param name="startingTime"></param>
        /// <returns></returns>
        private DigestSection GetOrCreateWithoutLocked(DateTime startingTime)
        {
            DigestSection section;

            if (this.dictionary.TryGetValue(startingTime, out section))
            {
                return section;
            }

            DigestPeriod period = this.owner.DigestPeriod;

            if (startingTime < this.range.Start)
            {
                List<DigestSection> created = new List<DigestSection>();
                DateTime current = startingTime;

                while (current < this.range.Start)
                {
                    created.Add(new DigestSection(this.owner, current));
                    current = DigestPeriodUtility.NextTime(period, current);
                }

                foreach (DigestSection item in created)
                {
                    this.dictionary[item.StartingTime] = item;
                }

                this.list.InsertRange(0, created);
                this.range = new DateTimeSegment(startingTime, this.range.End);
                this.isLossing = true;
            }
            else if (startingTime > this.range.End)
            {
                DateTime current = DigestPeriodUtility.NextTime(period, this.range.End);

                while (current <= startingTime)
                {
                    DigestSection item = new DigestSection(this.owner, current);
                    this.dictionary[current] = item;
                    this.list.Add(item);
                    current = DigestPeriodUtility.NextTime(period, current);
                }

                this.range = new DateTimeSegment(this.range.Start, startingTime);
                this.isLossing = true;
            }

            if (!this.dictionary.TryGetValue(startingTime, out section))
            {
                // 兜底：单点创建（周期不是 startingTime 的整数倍时会出现）
                section = new DigestSection(this.owner, startingTime);
                this.dictionary[startingTime] = section;
                this.list.Add(section);
                this.isLossing = true;
            }

            return section;
        }

        /// <summary>
        /// 全部片段（按时间升序的副本）
        /// </summary>
        /// <returns></returns>
        public IList<DigestSection> Snapshot()
        {
            lock (this.syncRoot)
            {
                return new List<DigestSection>(this.list);
            }
        }
    }
}

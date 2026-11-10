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
using System.Diagnostics;
using Ea.Data;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 单个摘要片段：起点时间 + 状态 + 计时统计。
    /// 统计信息只放内存，不占状态表列（与源系统一致）。
    /// </summary>
    public sealed class DigestSection
    {
        private readonly IDigestOwner parent;
        private readonly Comb id;
        private readonly DateTime startingTime;

        private DigestSectionStatus status;
        private DigestSectionChangeStatus changeStatus;

        private int digestCount;
        private TimeSpan digestTotalTimeConsuming;
        private DateTime latestDigestAt;
        private TimeSpan latestDigestTimeConsuming;

        /// <summary>
        /// 从状态行恢复
        /// </summary>
        internal DigestSection(IDigestOwner parent, Edata data, IDigestSectionStore store)
        {
            this.parent = parent;
            this.id = data.Id;
            this.startingTime = data.GetDateTime(store.FieldStartingTime);
            this.status = (DigestSectionStatus)data.GetInt32(store.FieldStatus);
            this.changeStatus = DigestSectionChangeStatus.Normal;
        }

        /// <summary>
        /// 新建（状态表中不存在）
        /// </summary>
        internal DigestSection(IDigestOwner parent, DateTime startingTime)
        {
            this.parent = parent;
            this.id = Comb.NewComb();
            this.startingTime = startingTime;
            this.status = DigestSectionStatus.Initial;
            this.changeStatus = DigestSectionChangeStatus.New;
        }

        /// <summary>
        /// 片段起点时间（即片段身份）
        /// </summary>
        public DateTime StartingTime
        {
            get { return this.startingTime; }
        }

        /// <summary>
        /// 状态
        /// </summary>
        public DigestSectionStatus Status
        {
            get { return this.status; }
        }

        /// <summary>
        /// 相对状态表的变更状态
        /// </summary>
        public DigestSectionChangeStatus ChangeStatus
        {
            get { return this.changeStatus; }
        }

        /// <summary>
        /// 已重算次数（仅内存）
        /// </summary>
        public int DigestCount
        {
            get { return this.digestCount; }
        }

        /// <summary>
        /// 累计耗时（仅内存）
        /// </summary>
        public TimeSpan DigestTotalTimeConsuming
        {
            get { return this.digestTotalTimeConsuming; }
        }

        /// <summary>
        /// 最近一次重算的时间（仅内存）
        /// </summary>
        public DateTime LatestDigestAt
        {
            get { return this.latestDigestAt; }
        }

        /// <summary>
        /// 最近一次重算的耗时（仅内存）
        /// </summary>
        public TimeSpan LatestDigestTimeConsuming
        {
            get { return this.latestDigestTimeConsuming; }
        }

        /// <summary>
        /// 设置状态。
        /// 状态未变化时必须直接返回：否则会把刚重算完的片段重新标脏，或每轮重复落库。
        /// </summary>
        /// <param name="newStatus"></param>
        internal void SetStatusWithoutLocked(DigestSectionStatus newStatus)
        {
            if (newStatus == this.status)
            {
                return;
            }

            this.status = newStatus;

            if (this.changeStatus == DigestSectionChangeStatus.Normal)
            {
                this.changeStatus = DigestSectionChangeStatus.Changed;
            }
        }

        /// <summary>
        /// 执行重算。调用方必须已持有父集合的锁。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="force"></param>
        /// <returns>写入目标表的行数</returns>
        internal int DigestWithoutLocked(IRunningContext runningContext, bool force)
        {
            if (!force && this.status == DigestSectionStatus.Valid)
            {
                return 0;
            }

            DateTimeSegment segment = DigestPeriodUtility.ParsePeriod(
                this.parent.DigestPeriod, this.startingTime);

            this.latestDigestAt = DateTime.Now;
            Stopwatch stopwatch = Stopwatch.StartNew();

            int affected = this.parent.Merge(runningContext, segment);

            stopwatch.Stop();
            this.latestDigestTimeConsuming = stopwatch.Elapsed;
            this.digestTotalTimeConsuming += this.latestDigestTimeConsuming;
            this.digestCount++;

            return affected;
        }

        /// <summary>
        /// 清除变更状态（落库后调用）
        /// </summary>
        internal void ClearChangeStatus()
        {
            this.changeStatus = DigestSectionChangeStatus.Normal;
        }

        /// <summary>
        /// 生成用于落库的状态行（字段名全部来自 store，不硬编码）
        /// </summary>
        /// <param name="store"></param>
        /// <returns></returns>
        internal Edata CreateEdata(IDigestSectionStore store)
        {
            Edata data = new Edata(store.Entity);
            data.SetId(this.id);
            data[store.FieldEntityName] = this.parent.EntityName;
            data[store.FieldStartingTime] = this.startingTime;
            data[store.FieldStatus] = (int)this.status;
            return data;
        }
    }
}

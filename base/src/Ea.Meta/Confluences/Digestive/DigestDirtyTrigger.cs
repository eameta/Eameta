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
using System.Reflection;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要脏标记触发器：来源数据变更时，把对应的时间片段标脏。
    /// 注意：不要在这里再判断"侦听字段是否变化"，基类已经用并集位集合判定过了。
    /// </summary>
    internal sealed class DigestDirtyTrigger : AbstractDataTrigger
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Confluence confluence;
        private readonly IList<ConfluentSource> sources;

        /// <summary>
        /// 用于新增/删除（不需要字段位）
        /// </summary>
        public DigestDirtyTrigger(
            Comb id,
            Confluence confluence,
            IList<ConfluentSource> sources,
            string listenedEntityName,
            DataStatus dataStatus)
            : base(id, listenedEntityName, dataStatus, null, DataTriggerStage.After)
        {
            this.confluence = confluence;
            this.sources = sources;
            this.SourceMetaModel = confluence;
        }

        /// <summary>
        /// 用于修改（必须传字段位集合，且 Entity.Name 必须等于 listenedEntityName）
        /// </summary>
        public DigestDirtyTrigger(
            Comb id,
            Confluence confluence,
            IList<ConfluentSource> sources,
            string listenedEntityName,
            EntityFieldBits listenFieldBits)
            : base(id, listenedEntityName, DataStatus.Existing, listenFieldBits, DataTriggerStage.After)
        {
            this.confluence = confluence;
            this.sources = sources;
            this.SourceMetaModel = confluence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return "摘要表“" + this.confluence.TargetEntityName + "”的数据源变更";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            try
            {
                this.TriggerImpl(runningContext, data);
            }
            catch (Exception ex)
            {
                // 基类会把异常包成 EaException 抛回业务保存流程；
                // 摘要标记失败不应导致业务数据保存失败，因此在这里吞掉并记日志。
                Logger.Error(
                    "标记摘要表 " + this.confluence.TargetEntityName + " 脏片段失败。数据："
                    + data.EntityName, ex);
            }
        }

        private void TriggerImpl(IRunningContext runningContext, Edata data)
        {
            // 修改场景才需要旧值：新增/删除没有"修改前的值"
            Edata original = data.Status == DataStatus.Existing ? data.GetOriginal() : null;

            IList<DateTime> dirties = ComputeDirtyTimes(this.sources, data, original);

            if (dirties.Count == 0)
            {
                return;
            }

            DigestInfo digestInfo = DigestInfo.Get(runningContext, this.confluence.TargetEntityName);
            if (digestInfo == null)
            {
                return;
            }

            foreach (DateTime dirty in dirties)
            {
                digestInfo.Sections.SetStatus(dirty, DigestSectionStatus.Dirty);
            }
        }

        /// <summary>
        /// 计算一次数据变更需要标脏的时间点（纯函数，便于单测）。
        /// <para>
        /// 当前值所在片段永远要标脏；修改场景下旧值所在片段也要标脏，
        /// 否则"3 月的单据改到 4 月"会让 3 月的摘要仍包含这条数据。
        /// 时间没变时新旧值相同，由去重消除。
        /// </para>
        /// </summary>
        /// <param name="sources">同一被侦听实体上的数据源集合</param>
        /// <param name="current">当前值</param>
        /// <param name="original">修改前的值；新增/删除时为 null</param>
        /// <returns>去重后的时间点</returns>
        internal static IList<DateTime> ComputeDirtyTimes(IList<ConfluentSource> sources, Edata current, Edata original)
        {
            List<DateTime> dirties = new List<DateTime>();

            if (sources == null || current == null)
            {
                return dirties;
            }

            foreach (ConfluentSource source in sources)
            {
                AddDirty(dirties, current, source);
            }

            if (original != null)
            {
                foreach (ConfluentSource source in sources)
                {
                    AddDirty(dirties, original, source);
                }
            }

            return dirties;
        }

        private static void AddDirty(List<DateTime> dirties, Edata data, ConfluentSource source)
        {
            if (string.IsNullOrEmpty(source.DigestStandardTimeFieldName))
            {
                return;
            }

            DateTime dateTime = data.GetDateTime(source.DigestStandardTimeFieldName);

            if (DigestPeriodUtility.IsMarginal(dateTime))
            {
                // 边界时间不属于任何片段，绝不能标脏（否则区间会被拉到 0001~9999）
                // Confluence 在设计期/单测环境下可能为空，不要在这里 NRE
                if (source.Confluence == null || !source.Confluence.IgnoreMarginDateTime)
                {
                    Logger.Info(
                        "汇合表 " + (source.Confluence == null ? string.Empty : source.Confluence.TargetEntityName)
                        + " 的数据源 " + source.Brief + "(" + source.EntityName + ") 的摘要时间 " + dateTime + " 异常。");
                }

                return;
            }

            if (!dirties.Contains(dateTime))
            {
                dirties.Add(dateTime);
            }
        }
    }
}

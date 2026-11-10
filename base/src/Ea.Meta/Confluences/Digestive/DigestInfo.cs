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
using Ea.Logging;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 一张摘要表的整体摘要信息：周期 + 片段集合。
    /// </summary>
    public sealed class DigestInfo : IDigestOwner
    {
        private static readonly ILogger logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly DigestSectionCollection sections;

        /// <summary>
        /// 创建 <see cref="DigestInfo"/> 对象。
        /// </summary>
        /// <param name="confluence"></param>
        /// <param name="store"></param>
        /// <param name="initials">该摘要表的状态行（升序）；可为空</param>
        internal DigestInfo(Confluence confluence, IDigestSectionStore store, IList<Edata> initials)
        {
            ArgumentValidation.CheckNull(nameof(confluence), confluence);
            ArgumentValidation.CheckNull(nameof(store), store);

            if (!confluence.IsDigest)
            {
                throw new ConfluenceException(
                    $"表“{confluence.TargetEntityName}”不是摘要表，不能创建摘要信息。");
            }

            this.Confluence = confluence;
            this.sections = new DigestSectionCollection(this, store, initials);
        }

        /// <summary>
        /// 对应的汇合定义
        /// </summary>
        public Confluence Confluence { get; }

        /// <summary>
        /// 摘要表名
        /// </summary>
        public string EntityName
        {
            get { return this.Confluence.TargetEntityName; }
        }

        /// <summary>
        /// 摘要周期
        /// </summary>
        public DigestPeriod DigestPeriod
        {
            get { return this.Confluence.DigestPeriod; }
        }

        /// <summary>
        /// 片段集合
        /// </summary>
        public DigestSectionCollection Sections
        {
            get { return this.sections; }
        }

        /// <summary>
        /// 重算所有脏片段。每次只处理一个，避免长事务。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns>处理的片段数</returns>
        public int Roll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            return RollSections(
                this.sections.SnapshotDirty(),
                delegate(DateTime startingTime) { return this.Digest(runningContext, startingTime, false); },
                delegate { this.sections.Check(runningContext); },
                delegate(DateTime startingTime, Exception ex)
                {
                    logger.Error(
                        "摘要表“" + this.EntityName + "”重算片段 " + startingTime + " 失败，保留脏标记待下轮重试。", ex);
                });
        }

        /// <summary>
        /// 逐个处理脏片段：单个片段失败不能拖垮整张表，
        /// 失败片段保留 Dirty 状态，下一轮再试。
        /// <para>
        /// 抽成静态方法是为了能在没有元数据环境时单测这条容错语义。
        /// </para>
        /// </summary>
        /// <param name="dirtyTimes">待处理的片段起始时间</param>
        /// <param name="digest">处理一个片段，返回值透传给调用方累计</param>
        /// <param name="afterEach">每处理一个片段后的落库动作（成功失败都要调，避免已完成的片段丢失进度）</param>
        /// <param name="onError">单个片段失败时的回调；可为 null（静默吞掉）</param>
        /// <returns>处理成功的片段数</returns>
        internal static int RollSections(
            IEnumerable<DateTime> dirtyTimes,
            Func<DateTime, int> digest,
            Action afterEach,
            Action<DateTime, Exception> onError)
        {
            ArgumentValidation.CheckNull(nameof(dirtyTimes), dirtyTimes);
            ArgumentValidation.CheckNull(nameof(digest), digest);

            int done = 0;
            foreach (DateTime startingTime in dirtyTimes)
            {
                try
                {
                    digest(startingTime);
                    done++;
                }
                catch (Exception ex)
                {
                    if (onError != null)
                    {
                        onError(startingTime, ex);
                    }
                }

                // 每处理完一个片段就把状态落库，避免中途崩溃后整轮工作全部丢失
                if (afterEach != null)
                {
                    afterEach();
                }
            }

            return done;
        }

        /// <summary>
        /// 重算指定时间所在的片段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="anyTime"></param>
        /// <param name="force"></param>
        /// <returns>写入目标表的行数</returns>
        public int Digest(IRunningContext runningContext, DateTime anyTime, bool force)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            return this.sections.Digest(runningContext, anyTime, force);
        }

        /// <summary>
        /// 重算一个时间段（<see cref="IDigestOwner"/> 的实现）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segment"></param>
        /// <returns>写入目标表的行数</returns>
        public int Merge(IRunningContext runningContext, DateTimeSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(segment), segment);

            return this.Confluence.Merge(runningContext, segment);
        }

        /// <summary>
        /// 取指定摘要表的摘要信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns>找不到（未配置状态表、不是摘要表、定义无效）时返回 null</returns>
        public static DigestInfo Get(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IDigestInfoService>().Get(entityName);
        }
    }
}

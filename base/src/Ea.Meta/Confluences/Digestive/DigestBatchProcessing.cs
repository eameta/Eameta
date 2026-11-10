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
using System.Runtime.InteropServices;
using Ea.Batch;
using Ea.Xml;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要重算批处理：一个子项 = 一个时间片段。
    /// <para>
    /// 走平台的批量任务机制（<see cref="BatchProcessing"/>）：每个子项在独立事务里执行，
    /// 前端由 <c>Ea.UI.bpButton</c> 反复推进，进度与失败原因都落在
    /// <c>BatchProcessing</c>/<c>BatchProcessingItem</c> 两张系统表里。
    /// </para>
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a7c1d3e5-6f82-4b3a-9c04-5d6e7f8a9b01")]
    public sealed class DigestBatchProcessing : BatchProcessing
    {
        /// <summary>
        /// 目标摘要表名（随任务一起序列化持久化）
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 持久化任务（<see cref="BatchProcessing.Save"/> 是 protected，
        /// 创建任务的 handler 在另一个程序集里，需要一个公开入口）。
        /// </summary>
        /// <param name="runningContext"></param>
        public void Persist(IRunningContext runningContext)
        {
            this.Save(runningContext);
        }

        /// <summary>
        /// 处理一个片段：清段 → 重算 → 回插 → 状态落库
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            DateTime startingTime = Plain.DeserializeDateTime(taskItem.Content);

            DigestInfo digestInfo = DigestInfo.Get(runningContext, this.EntityName);
            if (digestInfo == null)
            {
                throw new ConfluenceException(
                    "摘要表“" + this.EntityName + "”没有可用的摘要信息（状态表未绑定或汇合定义无效）。");
            }

            digestInfo.Digest(runningContext, startingTime, true);
            digestInfo.Sections.Check(runningContext);
        }
    }
}

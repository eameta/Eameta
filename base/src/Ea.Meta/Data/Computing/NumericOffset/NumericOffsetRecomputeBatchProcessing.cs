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

using Ea.Batch;
using Ea.Data.Command;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 重算数值偏移后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a41c7403-1a98-468b-90ec-e70227b1fe0e")] //03741ca4981a8b4690ece70227b1fe0e
    public sealed class NumericOffsetRecomputeBatchProcessing : EdataBatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static NumericOffsetEnsureTargetBatchProcessing Create(IRunningContext runningContext, int pageSize, ICriteria criteria)
        {
            return CreateAndPrepare<NumericOffsetEnsureTargetBatchProcessing>(runningContext, pageSize, null, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            if (string.IsNullOrEmpty(taskItem.Content))
            {
                return;
            }

            foreach(string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                Edata targetData = Inquiry.Get(runningContext, targetDataKey);
                NumericOffsetTarget numericOffsetTarget;
                if (runningContext.Service<IBentityComputingService>().TryGetTarget(targetData.EntityName, out numericOffsetTarget))
                {
                    numericOffsetTarget.Recompute(runningContext, targetData);
                }
                if (targetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}

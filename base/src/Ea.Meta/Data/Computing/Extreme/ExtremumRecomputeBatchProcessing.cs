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

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 重算极值后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("0a797e03-6102-4728-b5f2-8391f908e589")] //037e790a02612847b5f28391f908e589
    public sealed class ExtremumRecomputeBatchProcessing : EdataBatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static ExtremumEnsureTargeBatchProcessing Create(IRunningContext runningContext, int pageSize, ICriteria criteria)
        {
            return CreateAndPrepare<ExtremumEnsureTargeBatchProcessing>(runningContext, pageSize, null, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            foreach(string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                Edata targetData = Inquiry.Get(runningContext, targetDataKey);
                ExtremumTarget target;
                if (runningContext.Service<IBentityComputingService>().TryGetTarget(targetData.EntityName, out target))
                {
                    target.Recompute(runningContext, targetData);
                }
                if (targetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}

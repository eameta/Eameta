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
using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dec07e03-a1a9-475a-a9d4-c04d5b877d5f")] //037ec0dea9a15a47a9d4c04d5b877d5f
    public sealed class BfieldFormulaRecomputeBatchProcessing : EdataBatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            foreach (string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                Edata targetData = Inquiry.Get(runningContext, targetDataKey);
                Bentity bentity = runningContext.Service<IBentityService>().Get(targetDataKey.EntitySn);
                bentity.CalculateFormulas(runningContext, targetData);
                if (targetData.IsUpdated())
                {
                    DataIslandBatcher.Get(runningContext).Modify(targetDataKey, targetData.Diff());
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}

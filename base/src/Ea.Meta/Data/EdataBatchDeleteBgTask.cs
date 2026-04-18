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

using Antlr.Runtime;
using Ea.Background.Tasking;
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2aac8303-41a8-4099-993e-be040a0d7891")] //0383ac2aa8419940993ebe040a0d7891
    public sealed class EdataBatchDeleteBgTask : EdataBgTask
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem)
        {
            if (Comment == nameof(WithoutId))
            {
                string[] args = Plain.DeserializeStringArray(taskItem.Content);
                string entityName = args[0];
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(entityName);
                if (!string.IsNullOrEmpty(args[1]))
                {
                    criteria.Add(runningContext.Kernel.Plain.Deserialize<Expression>(args[1]));
                }
                criteria.Delete();
            }
            else
            {
                foreach (string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
                {
                    DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                    EdataDeleteCommand.Execute(runningContext, targetDataKey);
                }
            }
        }
    }
}

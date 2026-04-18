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

using Ea.Background.Tasking;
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
    /// 重算树形码
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("26509903-a72e-440f-af2c-030981e9ead8")] //039950262ea70f44af2c030981e9ead8
    public sealed class TreecodeRecomputeBgTask : EdataBgTask
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem)
        {
            foreach (string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                Edata targetData = Inquiry.Get(runningContext, targetDataKey);
                Bentity bentity = runningContext.Service<IBentityService>().Get(targetDataKey.EntitySn);
                if (!targetData.GetComb(bentity.Entity.Tree.ParentSicite.LocalIdFieldName).IsEmpty)
                {
                    // 跳过非根节点
                    continue;
                }
                
                BentityTreeUtil.RecalculateTreecode(runningContext, targetData);
            }
        }
    }
}

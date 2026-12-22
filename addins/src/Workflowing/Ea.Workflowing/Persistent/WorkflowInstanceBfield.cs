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

using Ea.Data;
using Ea.Data.Primitive;
using Ea.Data.Spec;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 流程实例字段（显示流程实例标题）
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(CombType))]
    [XmlSerializable]
    [GuidAttribute("a1b2c3d4-e5f6-4789-9abc-def012345678")] //d4c3b2a1f6e589479abcdef012345678
    public sealed class WorkflowInstanceBfield : AbstractCombBfield
    {
        /// <summary>
        /// 获取流程实例的显示文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            Comb instanceId = (Comb)value;
            if (instanceId.IsEmpty)
            {
                return null;
            }

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            return Inquiry.TryGetToken(runningContext, bentitySpec.EntityName, instanceId, out string token) ? token : null;
        }
    }
}

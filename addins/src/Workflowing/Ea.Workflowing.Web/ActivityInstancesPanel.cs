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

using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Web;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 流程节点实例列表面板
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [Children]
    [GuidAttribute("7e1a9103-45f3-4b83-aca7-91e914289975")] //03911a7ef345834baca791e914289975
    public sealed class ActivityInstancesPanel : BentityOperationMultiEdataPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="criteria"></param>
        protected override void ProcessFilterCondition(DataContext dataContext, ICriteria criteria)
        {
            base.ProcessFilterCondition(dataContext, criteria);

            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(RunningContext);
            WorkflowInstance workflowInstance = dataContext.Get<WorkflowInstance>();
            criteria.Add(VariableExpression.Eq(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName, workflowInstance.Id))
                .Add(VariableExpression.Ne(bentitySpec.StatusBfield.EntityFieldName, 0));
        }
    }
}

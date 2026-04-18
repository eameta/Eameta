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
using System.Linq;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Design;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Data.Operational;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Persistent;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ActivityInstanceProcessPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is ActivityInstanceProcess ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();

            Kernel kernel = runningContext.Kernel;
            WorkflowBentitySpec workflowBentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            WorkflowWorkItemBentitySpec workflowParticipantBentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);
            ExpressionResource expressionResource;
            root.SetDesiningRunningContext(runningContext);
            try
            {
                expressionResource = root.ExpressionResource;
            }
            finally
            {
                root.UnsetDesiningRunningContext(GetType().FullName);
            }

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<NormalHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Head)
                .AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Body)
                .AppendTo<HtmlDiv>(root.Controls);

            // 流程实例数据面板
            ControlAnatomy.Create<WorkflowInstanceDataPanel>(runningContext)
                .AppendTo(body.Controls);

            // 工作项处理面板
            QueryOperation workItemQueryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, workflowParticipantBentitySpec.EntityName);

            BentityOperationSingleEdataPanel workItemQueryPanel = new BentityOperationSingleEdataPanel()
                .AppendTo<BentityOperationSingleEdataPanel>(body.Controls);
            workItemQueryPanel.OperationId = workItemQueryOperation.Id;
            string workflowSourcePrefix = expressionResource.Variables.First(dir => dir.GetSpec<Entity>().Name == workflowBentitySpec.EntityName).GlobalName;
            workItemQueryPanel.FilterCondition = Expression.And(new EqExpression(workflowParticipantBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdField.ToExpression(), new VariableName(workflowSourcePrefix, null, Entity.DEFAULT_FIELD_ID).CreateVariable()),
                                                                new EqExpression(workflowParticipantBentitySpec.IsActiveBfield.EntityField.ToExpression(), TrueExpression.Instance),
                                                                new EqExpression(workflowParticipantBentitySpec.IsCompletedBfield.EntityField.ToExpression(), FalseExpression.Instance));
            workItemQueryPanel.Orders = new OrderCollection(Order.Asc(workflowParticipantBentitySpec.StartingAtBfield.EntityFieldName),
                                                            Order.Asc(workflowParticipantBentitySpec.OrdinalBfield.EntityFieldName));

            ControlAnatomy.Create<ActivityWorkItemModifyPanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ActivityWorkItemModifyPanelDynamicPresence>())
                .AppendTo(workItemQueryPanel.Controls);

            // 运行过程面板
            ControlAnatomy.Create<ActivityInstancesPanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ActivityInstancesPanelDynamicPresence>())
                .AppendTo(body.Controls);

            // 流程基本信息
            ControlAnatomy.Create<WorkflowInstanceProfilePanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<WorkflowInstanceProfilePanelDynamicPresence>())
                .AppendTo(body.Controls);
        }
    }
}

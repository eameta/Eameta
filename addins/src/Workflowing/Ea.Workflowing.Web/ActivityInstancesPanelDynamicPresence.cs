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
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using Ea.Globalization;
using Ea.Web.Css;
using Ea.Web.Data;
using Ea.Web.Data.Field;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 流程节点实例列表面板
    /// </summary>
    [GuidAttribute("a41a9103-b3a6-4254-8ed1-6b16ad276a16")] //03911aa4a6b354428ed16b16ad276a16
    sealed class ActivityInstancesPanelDynamicPresence : AbstractDynamicPresence<ActivityInstancesPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, ActivityInstancesPanel root)
        {
            Kernel kernel = runningContext.Kernel;
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);

            HtmlFieldset fieldset = new HtmlFieldset()
                .AddTitle(new HtmlText() { Value = new EnumText(WorkflowUsualText.RunProcessing) })
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(root.Controls);

            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, bentitySpec.EntityName);
            root.OperationId = operation.Id;

            Table table = ControlAnatomy.Create<Table>(runningContext)
                .AddCss(TableCssName.Table, TableCssName.TableSm, TableCssName.Second)
                .AppendTo<Table>(new HtmlDiv().AddCss(TableCssName.TableResponsive).SetIsShowClientId(true).AppendTo(fieldset.Body).Controls);

            TableColumn activityColumn = new TableColumn().AppendTo<TableColumn>(table.Controls);
            new TableCell()
                .SetStyleWidthRem(21)
                .Append(new HtmlText(new EnumText(WorkflowUsualText.Activities)))
                .AppendTo(activityColumn.Head);
            TableCell activityBodyCell = new TableCell()
                .AppendTo<TableCell>(activityColumn.Body);
            CreateActivityInstance(runningContext, bentitySpec, activityBodyCell);

            WorkflowWorkItemBentitySpec workItemBentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);
            TableColumn workItemsColumn = new TableColumn().AppendTo<TableColumn>(table.Controls);
            new TableCell()
                .Append(new HtmlText(new EnumText(WorkflowUsualText.WorkItems)))
                .AppendTo(workItemsColumn.Head);
            TableCell workItemsBodyCell = new TableCell().AppendTo<TableCell>(workItemsColumn.Body);
            CreateWorkItems(runningContext, workItemBentitySpec, workItemsBodyCell);
        }

        #region 节点内容

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="cell"></param>
        private void CreateActivityInstance(IRunningContext runningContext, WorkflowActivityBentitySpec bentitySpec, TableCell cell)
        {
            HtmlDiv titlePanel = new HtmlDiv().AppendTo<HtmlDiv>(cell.Controls);
            // 节点名
            new BfieldText(bentitySpec.EntityName, bentitySpec.ActivityNameBfieldName)
                .AppendTo(new HtmlSpan().AddCss(TextCssName.FontWeightBold).AppendTo(titlePanel.Controls).Controls);
            // 状态
            HtmlSpan statusBadge = new HtmlSpan().AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill, SpacingCssName.MS2)
                .Append(new BfieldText(bentitySpec.EntityName, bentitySpec.StatusBfieldName))
                .AppendTo<HtmlSpan>(titlePanel.Controls);
            statusBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgWarning, bentitySpec.StatusBfield.EntityField.BuildIn(ActivityInstanceStatus.Returned, ActivityInstanceStatus.Active, ActivityInstanceStatus.Forwarded, ActivityInstanceStatus.Unallocated, ActivityInstanceStatus.Overdue, ActivityInstanceStatus.Pre, ActivityInstanceStatus.Post)));
            statusBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgDanger, bentitySpec.StatusBfield.EntityField.BuildIn(ActivityInstanceStatus.Refuse, ActivityInstanceStatus.Withdrawn)));
            statusBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgSuccess, bentitySpec.StatusBfield.EntityField.BuildIn(ActivityInstanceStatus.Agree, ActivityInstanceStatus.Done)));
            statusBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgSecondary, bentitySpec.StatusBfield.EntityField.BuildIn(ActivityInstanceStatus.Inactive)));
            // 用时
            HtmlSpan timeconsumingPanel = new HtmlSpan().AddCss(ColorCssName.TextBodySecondary, TextCssName.Small, SpacingCssName.MS2)
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.TimeconsumingBfieldName)))
                .AppendTo<HtmlSpan>(titlePanel.Controls);
            new BfieldText(bentitySpec.EntityName, bentitySpec.TimeconsumingBfieldName)
                {
                    VisibleCondition = bentitySpec.CompletedAtBfield.EntityField.BuildNe(null, null, new ParameterExpression(MaxDateTimeOffsetHighParameter.NAME))
                }
                .AppendTo(timeconsumingPanel.Controls);
            new TimeconsumingView()
                {
                    VisibleCondition = bentitySpec.CompletedAtBfield.EntityField.BuildEq(null, null, new ParameterExpression(MaxDateTimeOffsetHighParameter.NAME)),
                    Start = bentitySpec.StartingAtBfield.EntityField.ToExpression(),
                    End = new ParameterExpression(AbstractSystemParameter.BuildName<CurrentDateTimeOffsetHighParameter>())
                }
                .AppendTo(timeconsumingPanel.Controls);

            HtmlDiv contentPanel = new HtmlDiv().AddCss(ColorCssName.TextBodySecondary, TextCssName.Small, SpacingCssName.MS4).AppendTo<HtmlDiv>(cell.Controls);

            // 结束时间
            new HtmlDiv()
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.StartingAtBfieldName)))
                .Append(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.StartingAtBfieldName })
                .AppendTo(contentPanel.Controls);

            // 发起时间
            new HtmlDiv()
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.CompletedAtBfieldName)))
                .Append(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.CompletedAtBfieldName })
                .AppendTo(contentPanel.Controls);

            // 说明
            new HtmlDiv()
                .Append(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.CommentBfieldName })
                .AppendTo(contentPanel.Controls);
        }

        #endregion

        #region 工作项内容

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="cell"></param>
        private void CreateWorkItems(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, TableCell cell)
        {
            ExpressionResource expressionResource;
            cell.SetDesiningRunningContext(runningContext);
            try
            {
                expressionResource = cell.ExpressionResource;
            }
            finally
            {
                cell.UnsetDesiningRunningContext(GetType().FullName);
            }

            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, bentitySpec.EntityName);

            BentityOperationMultiEdataPanel multiEdataPanel = new BentityOperationMultiEdataPanel();
            cell.Controls.Add(multiEdataPanel);
            multiEdataPanel.OperationId = operation.Id;
            string activitySourcePrefix = expressionResource.Variables.First(dir => dir.GetSpec<Entity>().Name == bentitySpec.ActivityInstanceBfield.TargetBentity.EntityName).GlobalName;
            multiEdataPanel.FilterCondition = new AndExpression(
                new EqExpression(bentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdField.ToExpression(), new VariableName(activitySourcePrefix, null, Entity.DEFAULT_FIELD_ID).CreateVariable()),
                bentitySpec.TypeBfield.EntityField.BuildEq(ActivityWorkItemType.Executor));
            multiEdataPanel.InitialOrders = new OrderCollection(Order.Asc(bentitySpec.OrdinalBfield.EntityFieldName));

            Repeater repeater = new Repeater().AppendTo<Repeater>(multiEdataPanel.Controls);
            RepeaterItem repeaterItem = new RepeaterItem().AppendTo<RepeaterItem>(repeater.Controls);
            CreateWorkItem(runningContext, bentitySpec, repeaterItem.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="container"></param>
        private void CreateWorkItem(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, ControlCollection container)
        {
            // 标题区
            HtmlDiv titlePanel = new HtmlDiv().AppendTo<HtmlDiv>(container);
            // 图标
            new HtmlSpan()
                .SetIcon(new Ea.Web.Iconic.SymbolIconKey("icon-people-16", "octicons"))
                .AddCss(BgCssName.TextBgLight, BorderCssName.RoundedCircle, DisplayCssName.DInlineBlock, SpacingCssName.ME1)
                .AppendTo(titlePanel.Controls);
            // 人员
            new BiciteBfieldHtml() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.UserBfieldName }
                .AddCss(BiciteBfieldHtmlCssName.Normal)
                .AppendTo(titlePanel.Controls);
            // 是否失效
            new BooleanBfieldBadge()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.IsInvalidBfieldName,
                // 已失效 时显示
                VisibleCondition = bentitySpec.IsInvalidBfield.EntityField.BuildEq(true)
            }
                .AddCss(SpacingCssName.MS2)
                .AppendTo(titlePanel.Controls);
            // 已激活/未激活
            new BooleanBfieldBadge()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.IsActiveBfieldName,
                // 未失效&&未激活 时显示
                VisibleCondition = Expression.And(
                    bentitySpec.IsInvalidBfield.EntityField.BuildEq(false),
                    bentitySpec.IsActiveBfield.EntityField.BuildEq(false))
            }
                .AddCss(SpacingCssName.MS2)
                .AppendTo(titlePanel.Controls);
            // 是否办结
            new BooleanBfieldBadge()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.IsCompletedBfieldName,
                // 未失效&&已激活&&无结果（同意或拒绝） 时显示
                VisibleCondition = Expression.And(
                    bentitySpec.IsInvalidBfield.EntityField.BuildEq(false),
                    bentitySpec.IsActiveBfield.EntityField.BuildEq(true),
                    bentitySpec.ResultBfield.EntityField.BuildEq(ActivityWorkItemResult.None))
            }
                .AddCss(SpacingCssName.MS2)
                .AppendTo(titlePanel.Controls);
            // 结果
            HtmlSpan resultBadge = new HtmlSpan()
            {
                // 有结果（同意或拒绝） 时显示
                VisibleCondition = bentitySpec.ResultBfield.EntityField.BuildNe(ActivityWorkItemResult.None)
            }
                .AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill, SpacingCssName.MS2)
                .Append(new BfieldText(bentitySpec.EntityName, bentitySpec.ResultBfieldName))
                .AppendTo<HtmlSpan>(titlePanel.Controls);
            resultBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgSuccess, bentitySpec.ResultBfield.EntityField.BuildEq(ActivityWorkItemResult.Agree)));
            resultBadge.CssName.Add(CssNameEnumItem.Create(BgCssName.TextBgDanger, bentitySpec.ResultBfield.EntityField.BuildEq(ActivityWorkItemResult.Refuse)));

            // 用时
            HtmlSpan timeconsumingPanel = new HtmlSpan().AddCss(ColorCssName.TextBodySecondary, TextCssName.Small, SpacingCssName.MS2)
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.TimeconsumingBfieldName)))
                .AppendTo<HtmlSpan>(titlePanel.Controls);
            new BfieldText(bentitySpec.EntityName, bentitySpec.TimeconsumingBfieldName)
            {
                VisibleCondition = bentitySpec.CompletedAtBfield.EntityField.BuildNe(null, null, new ParameterExpression(MaxDateTimeOffsetHighParameter.NAME))
            }
                .AppendTo(timeconsumingPanel.Controls);
            new TimeconsumingView()
            {
                VisibleCondition = bentitySpec.CompletedAtBfield.EntityField.BuildEq(null, null, new ParameterExpression(MaxDateTimeOffsetHighParameter.NAME)),
                Start = bentitySpec.StartingAtBfield.EntityField.ToExpression(),
                End = new ParameterExpression(AbstractSystemParameter.BuildName<CurrentDateTimeOffsetHighParameter>())
            }
                .AppendTo(timeconsumingPanel.Controls);


            // 内容区
            HtmlDiv contentPanel = new HtmlDiv().AddCss(ColorCssName.TextBodySecondary, TextCssName.Small, SpacingCssName.MS4).AppendTo<HtmlDiv>(container);

            // 起止时间
            HtmlDiv startEndPanel = new HtmlDiv().AppendTo<HtmlDiv>(contentPanel.Controls);
            // 开始时间
            new HtmlSpan()
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.StartingAtBfieldName)))
                .Append(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.StartingAtBfieldName })
                .AppendTo(startEndPanel.Controls);
            // 结束时间
            new HtmlSpan()
                .AddCss(SpacingCssName.MS3)
                .Append(new HtmlLabel().AddCss(FormCssName.AnyLabel).Append(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.CompletedAtBfieldName)))
                .Append(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.CompletedAtBfieldName })
                .AppendTo(startEndPanel.Controls);

            // 备注
            HtmlDiv resultAndCommentPanel = new HtmlDiv().AppendTo<HtmlDiv>(contentPanel.Controls);

            HtmlDiv notePanel = new HtmlDiv().AppendTo<HtmlDiv>(resultAndCommentPanel.Controls);
            notePanel.VisibleCondition = bentitySpec.NoteBfield.EntityField.BuildNe(string.Empty);
            new TextBfieldMultipleView()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.NoteBfieldName
            }
                .AppendTo(notePanel.Controls);

        }

        #endregion
    }
}

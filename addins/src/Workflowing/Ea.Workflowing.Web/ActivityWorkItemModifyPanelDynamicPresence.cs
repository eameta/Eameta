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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data.Field;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 流程工作项处理面板（审批、抄送）
    /// </summary>
    [GuidAttribute("c5e49603-c611-4fb7-9c39-3063b0954e39")] //0396e4c511c6b74f9c393063b0954e39
    sealed class ActivityWorkItemModifyPanelDynamicPresence : AbstractDynamicPresence<ActivityWorkItemModifyPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, ActivityWorkItemModifyPanel root)
        {
            Kernel kernel = runningContext.Kernel;
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);
            ModifyOperation modifyOperation = BentityOperation.NullSafeGetDefault<ModifyOperation>(runningContext, bentitySpec.EntityName);

            root.OperationId = modifyOperation.Id;

            HtmlFieldset fieldset = new HtmlFieldset()
                .AddTitle(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.TypeBfieldName})
                .AddSubtitle(new BfieldText() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.ActivityInstanceBfieldName })
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(root.Controls);

            FormPanel sheet = new FormPanel()
                .AppendTo<FormPanel>(fieldset.Body);

            BfieldFormGroup noteFormGroup = new BfieldFormGroup() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.NoteBfieldName }
                .SetColspanXl(12)
                .AppendTo<BfieldFormGroup>(sheet.Controls);
            noteFormGroup.Label.Add(new BfieldDisplayNameText(bentitySpec.EntityName, bentitySpec.NoteBfieldName));
            noteFormGroup.Body.Add(new TextBfieldTextArea() { EntityName = bentitySpec.EntityName, BfieldName = bentitySpec.NoteBfieldName });

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom()
                .AppendTo<ButtonsBar>(fieldset.Body);

            // 前后加签按钮组
            HtmlDiv prePostButtonGroup = new HtmlDiv().AddCss(BtnGroupCssName.BtnGroup).AppendTo<HtmlDiv>(buttonsBar.Left);
            // 前加签
            new AddPreManualActivityHyperlink()
                .SetContent(new EnumText(WorkflowUsualText.AddPreManualActivity))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(prePostButtonGroup.Controls);
            // 后加签
            new AddPostManualActivityHyperlink()
                .SetContent(new EnumText(WorkflowUsualText.AddPostManualActivity))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(prePostButtonGroup.Controls);

            // 同意、拒绝和办理按钮
            ActivityExecutorButtons executorButtons = new ActivityExecutorButtons() { OperationId = modifyOperation.Id }
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo<ActivityExecutorButtons>(buttonsBar.Right);
            executorButtons.VisibleCondition = bentitySpec.TypeBfield.EntityField.BuildEq(ActivityWorkItemType.Executor);
            executorButtons.Filling = new ModifyOperationButtonFilling();
            executorButtons.Filling.Items.Add(new ExpressionToBfieldFillingItem()
            {
                Expression = TrueExpression.Instance,
                TargetBfieldName = bentitySpec.TriggerCompleteBfieldName
            });

            // 抄送知晓
            ModifyOperationButton saveAndExecute = new ModifyOperationButton() { OperationId = modifyOperation.Id }
                .SetContent(new EnumText(WorkflowUsualText.ActivityComplete))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo<ModifyOperationButton>(buttonsBar.Right);
            saveAndExecute.VisibleCondition = bentitySpec.TypeBfield.EntityField.BuildIn(ActivityWorkItemType.Cc);
            saveAndExecute.Filling = new ModifyOperationButtonFilling();
            saveAndExecute.Filling.Items.Add(new ExpressionToBfieldFillingItem()
            {
                Expression = TrueExpression.Instance,
                TargetBfieldName = bentitySpec.TriggerCompleteBfieldName
            });

            // 仅保存
            new ModifyOperationButton() { OperationId = modifyOperation.Id }
                .SetContent(new EnumText(WorkflowUsualText.ActivitySaveOnly))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary)
                .AppendTo(buttonsBar.Right);
        }
    }
}

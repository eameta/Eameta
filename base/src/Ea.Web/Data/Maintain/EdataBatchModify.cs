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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Maintain;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Json;
using Ea.Web.Data.Field;
using Ea.Web.Expressive.Normal;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("b79c8303-e088-463a-a660-b6ad44290ff3")] //03839cb788e03a46a660b6ad44290ff3
    internal sealed class EdataBatchModify : AbstractEdataBatchPage
    {
        const string JS = @"function toggleField(el){
    let tr = $(el).parent().parent(), input = tr.find('input').not(el), label = tr.find('label.field-title'), inputGroupText = tr.find('div.input-group-text');
    if (el.checked){
        input.removeAttr('disabled');
        label.addClass('text-primary');
        inputGroupText.addClass('bg-light');
    }else{
        input.attr('disabled', 'on');
        label.removeClass('text-primary');
        inputGroupText.removeClass('bg-light');
    }
};";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            BatchModification batchModification = new BatchModification();
            current.Set(batchModification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<BatchModification>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataBatchModify, Bentity.DisplayName.Get(RunningContext));
            PageSubtitle = Bentity.EntityName;
            Script.RegisterAfterJs(JS);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBody(HtmlDiv body)
        {
            base.CreateBody(body);

            FlowCellPanel cellPanel = new FlowCellPanel();
            body.Controls.Add(cellPanel);
            cellPanel.AddCss(FlowCellPanelCssName.Form);
            cellPanel.Columns = "*,*,*";

            foreach(EntityField entityField in Bentity.Entity.Fields)
            {
                if (entityField.IsLob || entityField == Bentity.Entity.IdField)
                {
                    continue;
                }
                CreateField(cellPanel, entityField);
            }

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.NextStep));
            bottom.Right.Add(button);
            button.FollowupAction = ButtonFollowupAction.None;
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        /// <param name="entityField"></param>
        private void CreateField(FlowCellPanel cellPanel, EntityField entityField)
        {
            HtmlInputCheckBox checkBox = new HtmlInputCheckBox();
            checkBox.Value = entityField.Name;
            checkBox.AddAttribute(HtmlAttribute.Onclick, "toggleField(this)");
            cellPanel.CreateBody(checkBox).AddCss(TextCssName.TextCenter).AddStyle(HtmlStyle.Width, 3);

            cellPanel.CreateFormTitle(new HtmlLabel().SetContent(GetDisplayName(entityField)).AddCss("field-title"))
                .AddStyle(HtmlStyle.Width, 17);

            cellPanel.CreateBody(new ValueOrExpressionInput() { EntityField = entityField });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Collect();

            BatchModification batchModification = DataContext.Get<BatchModification>();

            // 尝试修改（不保存）一条数据，检测错误
            Edata first = Inquiry.Get(RunningContext, DataContext.Get<DataKey>(PARM_FIRST));
            using (ITransactionalRunningContext trc = RunningContext.BeginTransaction("测试一条数据"))
            {
                batchModification.Apply(trc, first);
                // 不提交事务，回滚
            }

            JsonObject postBody = new JsonObject();
            postBody.AddValue(PARAM_QUERY, XmlUtil.Serialize(Kernel, DataContext.Get<QueryConditions>()))
                .AddValue(PARM_EXPRESSION_RESOURCE, Kernel.Plain.Serialize(DataContext.Get<ExpressionResource>()))
                .AddValue(PARM_COUNT, DataContext.Get<int>(PARM_COUNT))
                .AddValue(PARM_FIRST, DataContext.Get<DataKey>(PARM_FIRST).ToString())
                .AddValue(EdataBatchModifyConfirm.PARM_BATCH_MODIFICATION, XmlUtil.Serialize(Kernel, batchModification));

            HttpContext.WriteJson4Redirect(UrlBuilder.Create<EdataBatchModifyConfirm>(Kernel).Add(PARAM_ENTITY, Bentity.EntityName).ToAbsoluteUrl(RunningContext, Request),
                false, postBody);
        }

        #region 编辑控件

        /// <summary>
        /// 
        /// </summary>
        private sealed class ValueOrExpressionInput: Control
        {
            readonly HtmlInputString input;
            readonly HtmlInputCheckBox expressionCheckBox;

            /// <summary>
            /// 
            /// </summary>
            public ValueOrExpressionInput()
            {
                HtmlDiv inputGroup = new HtmlDiv();
                Controls.Add(inputGroup.AddCss(InputGroupCssName.InputGroup));

                expressionCheckBox = new HtmlInputCheckBox();
                expressionCheckBox.AddAttribute(HtmlAttribute.Disabled, "on");
                expressionCheckBox.WrapLabel("表达式", true, true)
                    .AppendTo(new HtmlDiv().AddCss(InputGroupCssName.InputGroupText).AppendTo(inputGroup.Controls).Controls);

                input = new HtmlInputString();
                input.AddAttribute(HtmlAttribute.Disabled, "on");
                input.AppendTo(inputGroup.Controls);
            }

            /// <summary>
            /// 
            /// </summary>
            public EntityField EntityField
            {
                get;
                set;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="prodromal"></param>
            protected override void CollectControl(bool prodromal)
            {
                BatchModification batchModification = DataContext.Get<BatchModification>();

                string rawValue;
                if (!input.TryGetPostBackValue(out rawValue))
                {
                    batchModification.Items.Remove(EntityField.Name);
                    return;
                }

                BatchModifyItem modifyItem = new BatchModifyItem();
                modifyItem.FieldName = EntityField.Name;
                modifyItem.EnableExpression = expressionCheckBox.IsChecked();
                if (modifyItem.EnableExpression)
                {
                    modifyItem.Expression = Kernel.Plain.Deserialize<Expression>(rawValue);
                }
                else
                {
                    modifyItem.Value = rawValue;
                }
                batchModification.Items.Add(modifyItem);
            }
        }

        #endregion
    }
}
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
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(MetaTextEnumBfieldExpressionPattern))]
    sealed class MetaTextEnumBfieldExpressionPattternEdit : AbstractExpressionPatternEdit<AbstractTextBfieldExpressionPattern<MetaTextEnumBfield>>
    {
        const string JS = @"(function(select, otherEl, inEl){
select.on('change', function(){
    if (select.val() == 'In'){
        otherEl.hide();
        inEl.show();
    }else{
        otherEl.show();
        inEl.hide();
    }
});
})";
        private Literal leftExpressionView;
        private HtmlInputString leftExpressionInput;
        private HtmlSelect<RelationalOperator> operatorSelect;
        private MetaTextEnumBfieldExpressionShortcutSelect rightExpressionSelect;

        private MetaTextEnumBfieldMultipleEdit rightInEdit;
        private AbstractHtmlElementControl rightInContainer;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            Expression left;
            Expression right;
            RelationalOperator @operator;
            if (Expression is RelationalExpression relational)
            {
                @operator = relational.GetRelationalOperator();
                left = relational.Left;
                right = relational.Right;
                VariableExpression.EnsureLeftVariable(ref left, ref right);
            }
            else if (Expression is InExpression inExpression)
            {
                @operator = RelationalOperator.In;
                left = inExpression.Left;
                right = null;
                rightInEdit.InitialCheckedValues = inExpression.GetStringArgs();
            }
            else
            {
                Visible = false;
                return;
            }

            // 左变量表达式
            leftExpressionInput.InitialValue = left.ToString();
            leftExpressionView.Value = VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, left);

            EntityField field = EntityVariable.GetField(Service<IEntityService>().Configurator, EditExpressionResource, left.As<VariableExpression>().VariableName);
            Bentity bentity = GetBentity(field.Parent.Name);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                rightExpressionSelect.Bfield = (MetaTextEnumBfield)bfield;
                rightInEdit.Bfield = (MetaTextEnumBfield)bfield;
            }

            // 运算符
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Eq), RelationalOperator.Eq));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ne), RelationalOperator.Ne));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.In), RelationalOperator.In));
            operatorSelect.InitialValue = @operator;

            Script.RegisterAfterJs( new JavascriptBuilder(JS).Append("(")
                .JQuery(operatorSelect)
                .Comma().JQuery(rightExpressionSelect)
                .Comma().JQuery(rightInContainer)
                .Append(");").ToString());

            // 右表达式
            rightExpressionSelect.EditExpressionResource = EditExpressionResource;

            if (operatorSelect.GetCurrentValue() == RelationalOperator.In)
            {
                rightExpressionSelect.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }
            else
            {
                rightInContainer.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                rightExpressionSelect.InitialValue = right;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            container.Add(Create<HtmlLabel>(leftExpressionView = new Literal()).AddCss(LayoutCssName.ColAuto));
            container.Add(leftExpressionInput = new HtmlInputString(HtmlInputType.Hidden));
            leftExpressionInput.PostBackValueEnable = false;

            container.Add(Create<HtmlDiv>(operatorSelect = new HtmlSelect<RelationalOperator>()).AddCss(LayoutCssName.ColAuto));
            operatorSelect.NonselectOptionEnable = false;
            operatorSelect.PostBackValueEnable = false;
            operatorSelect.AddCss(FormCssName.FormSelect, ConditionEditPageCssName.Operator);
            operatorSelect.IsShowClientId = true;
            operatorSelect.EnhancePluginEnable = false;

            container.Add(rightExpressionSelect = new MetaTextEnumBfieldExpressionShortcutSelect());
            rightExpressionSelect.IsShowClientId = true;

            container.Add(rightInContainer = Create<HtmlDiv>(rightInEdit = new MetaTextEnumBfieldMultipleEdit() { Inline = true }).AddCss(LayoutCssName.ColAuto));
            rightInContainer.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string leftString;
            if (!leftExpressionInput.TryGetPostBackValue(out leftString))
            {
                expression = null;
                return false;
            }

            Expression left = Kernel.Plain.Deserialize<Expression>(leftString);
            RelationalOperator @operator = operatorSelect.GetPostBackValue();

            if (@operator == RelationalOperator.In)
            {
                string[] values = rightInEdit.GetPostBackValue();
                expression = new InExpression(left, values);
                return true;
            }
            else
            {
                Expression right = rightExpressionSelect.GetPostBackValue();
                if (right == null)
                {
                    expression = null;
                    return false;
                }

                expression = RelationalExpression.Create(@operator, left, right);
                return true;
            }
        }
    }
}

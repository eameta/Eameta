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
using Ea.Expressive;
using Ea.Extensive;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(RecordSumRelationalExpressionPattern))]
    sealed class RecordSumRelationalExpressionPatternEdit : AbstractExpressionPatternEdit<RecordSumRelationalExpressionPattern>
    {
        private BentityInput targetInput;
        private Control conditionLabel;
        private ConditionEdit conditionEdit;
        private HtmlSelect<string> fieldSelect;
        private HtmlSelect<RelationalOperator> operatorSelect;
        private RecordSumRelationalExpressionRightShortcutSelect rightShortcutSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            RelationalExpression relationalExpression = (RelationalExpression)Expression;
            RecordSumExpression recordSumExpression;
            Expression rightExpression;
            if (relationalExpression.Left is RecordSumExpression)
            {
                recordSumExpression = (RecordSumExpression)relationalExpression.Left;
                rightExpression = relationalExpression.Right;
            }
            else
            {
                recordSumExpression = (RecordSumExpression)relationalExpression.Right;
                rightExpression = relationalExpression.Left;
            }

            string targetEntityName = recordSumExpression.Target.As<StringExpression>().Value;
            targetInput.InitialValue = targetEntityName;
            targetEntityName = targetInput.GetCurrentValue();

            if (string.IsNullOrEmpty(targetEntityName))
            {
                conditionLabel.Visible = conditionEdit.Visible = false;
            }
            else
            {
                ExpressionResource expressionResource = RecordSumRelationalExpressionPattern.CreateExpressionResource4Condition(RunningContext, targetEntityName, EditExpressionResource);
                conditionEdit.EditExpressionResource = expressionResource;
                conditionEdit.InitialValue = recordSumExpression.Condition;
            }

            foreach(AbstractNumericBfield bfield in GetBentity(targetEntityName).GetFields<AbstractNumericBfield>())
            {
                fieldSelect.AddOption(bfield.GetDesigningDisplayName(RunningContext), bfield.EntityFieldName);
            }
            fieldSelect.InitialValue = recordSumExpression.Field.As<StringExpression>().Value;

            foreach (RelationalOperator relationalOperator in EnumUtil.GetValuesOrSingleValues(typeof(RelationalOperator)))
            {
                if(relationalOperator == RelationalOperator.In || relationalOperator == RelationalOperator.Like)
                {
                    continue;
                }
                operatorSelect.AddOption(GetString(relationalOperator), relationalOperator);
            }
            operatorSelect.InitialValue = relationalExpression.GetRelationalOperator();
            operatorSelect.SortEnable = false;

            rightShortcutSelect.EditExpressionResource = EditExpressionResource;
            rightShortcutSelect.InitialValue = rightExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override object[] FormCssNames
        {
            get { return new object[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            HtmlDiv formInline = new HtmlDiv();
            formInline.AddCss(LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2).AppendTo(container);

            new HtmlLabel().SetContent("表").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            targetInput = new BentityInput()
                .AppendTo<BentityInput>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            targetInput.PostBackOnChange = true;

            conditionLabel = new HtmlLabel().SetContent("在").AddCss(LayoutCssName.ColAuto);
            conditionEdit = new ConditionEdit()
                .AppendTo<ConditionEdit>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            new HtmlLabel().SetContent("合计").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            fieldSelect = new HtmlSelect<string>()
                .AppendTo<HtmlSelect<string>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            operatorSelect = new HtmlSelect<RelationalOperator>()
                .AppendTo<HtmlSelect<RelationalOperator>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            formInline.Controls.Add(rightShortcutSelect = new RecordSumRelationalExpressionRightShortcutSelect());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string targetEntityName = targetInput.GetPostBackValue();
            if (String.IsNullOrEmpty(targetEntityName))
            {
                expression = null;
                return false;
            }
            string fieldName = fieldSelect.GetPostBackValue();

            Expression condition = conditionEdit.GetPostBackValue(TrueExpression.Instance);

            RecordSumExpression recordCountExpression = new RecordSumExpression(targetEntityName, fieldName, condition);
            RelationalOperator relationalOperator = operatorSelect.GetPostBackValue();
            Expression right = rightShortcutSelect.GetPostBackValue();
            expression = RelationalExpression.Create(relationalOperator, recordCountExpression, right);
            return true;
        }
    }
}

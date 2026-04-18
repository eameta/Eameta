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
    [Product(typeof(TextBfieldExpressionPattern))]
    sealed class TextBfieldExpressionPattternEdit : AbstractExpressionPatternEdit<TextBfieldExpressionPattern>
    {
        private Literal leftExpressionView;
        private HtmlInputString leftExpressionInput;
        private HtmlSelect<string> operatorSelect;
        private TextBfieldExpressionShortcutSelect rightExpressionSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            string @operator;
            Expression left, right;
            RelationalExpression relational = Expression as RelationalExpression;
            if (relational != null)
            {
                @operator = relational is EqExpression ? EqExpression.OPERATOR : NeExpression.OPERATOR;
                left = relational.Left;
                right = relational.Right;
                VariableExpression.EnsureLeftVariable(ref left, ref right);
            }
            else
            {
                LikeExpression like = (LikeExpression) Expression;
                @operator = LikeExpression.TOKEN;
                left = like.Left;
                right = like.Pattern;
            }

            // 左变量表达式
            leftExpressionInput.InitialValue = left.ToString();
            leftExpressionView.Value = VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, left);

            EntityField field = EntityVariable.GetField(Service<IEntityService>().Configurator, EditExpressionResource, left.As<VariableExpression>().VariableName);
            Bentity bentity = GetBentity(field.Parent.Name);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                rightExpressionSelect.Bfield = (AbstractTextBfield) bfield;
            }

            // 运算符
            operatorSelect.Options.Add(new ControlDataItem<string>(GetString(RelationalOperator.Eq), EqExpression.OPERATOR));
            operatorSelect.Options.Add(new ControlDataItem<string>(GetString(RelationalOperator.Ne), NeExpression.OPERATOR));
            operatorSelect.Options.Add(new ControlDataItem<string>(GetString(UsualText.Match), LikeExpression.TOKEN));
            operatorSelect.InitialValue = @operator;
            operatorSelect.SortEnable = false;

            // 右表达式
            rightExpressionSelect.EditExpressionResource = EditExpressionResource;
            rightExpressionSelect.InitialValue = right;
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

            container.Add(Create<HtmlDiv>(operatorSelect = new HtmlSelect<string>()).AddCss(LayoutCssName.ColAuto));
            operatorSelect.NonselectOptionEnable = false;
            operatorSelect.PostBackValueEnable = false;
            operatorSelect.AddCss(ConditionEditPageCssName.Operator);

            container.Add(rightExpressionSelect = new TextBfieldExpressionShortcutSelect());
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
            string @operator = operatorSelect.GetPostBackValue();
            Expression right = rightExpressionSelect.GetPostBackValue();

            if (right == null)
            {
                expression = null;
                return false;
            }

            expression = (@operator == EqExpression.OPERATOR ? (Expression) new EqExpression(left, right)
                                  : (@operator == NeExpression.OPERATOR
                                          ? (Expression) new NeExpression(left, right)
                                          : new LikeExpression(left, right)));
            return true;
        }
    }
}

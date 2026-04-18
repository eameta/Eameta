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
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractBiciteBfieldExpressionPattternEdit<TF> : AbstractExpressionPatternEdit<AbstractBiciteBfieldExpressionPattern<TF>> where TF: AbstractBiciteBfield
    {
        private Literal leftExpressionView;
        private HtmlInputString leftExpressionInput;
        private HtmlSelect<RelationalOperator> operatorSelect;
        private AbstractBiciteBfieldExpressionShortcutSelect<TF> rightExpressionSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            EntityConfigurator entityConfigurator = Service<IEntityService>().Configurator;

            Expression leftVariable, leftValue, rightVariable, rightValue;
            EntityBicite.ParseStandard(entityConfigurator, EditExpressionResource, Expression, out leftVariable, out leftValue, out rightVariable, out rightValue);
            RelationalOperator @operator = ((RelationalExpression) leftVariable.Parent).GetRelationalOperator();

            // 左变量表达式
            leftExpressionInput.InitialValue = Plain.Serialize(new string[] { leftVariable.ToString(), rightVariable.ToString() });
            leftExpressionView.Value = VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, leftVariable);

            EntityField field = EntityVariable.GetField(entityConfigurator, EditExpressionResource, leftVariable.As<VariableExpression>().VariableName);
            Bentity bentity = GetBentity(field.Parent.Name);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                rightExpressionSelect.Bfield = (TF) bfield;
            }

            // 运算符
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Eq), RelationalOperator.Eq));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ne), RelationalOperator.Ne));
            operatorSelect.InitialValue = @operator;

            // 右表达式
            rightExpressionSelect.EditExpressionResource = EditExpressionResource;
            rightExpressionSelect.InitialValues = new Expression[] {leftValue, rightValue};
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
            operatorSelect.EnhancePluginEnable = false;
            operatorSelect.SortEnable = false;

            container.Add(rightExpressionSelect = CreateShortcutSelect());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract AbstractBiciteBfieldExpressionShortcutSelect<TF> CreateShortcutSelect();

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

            Expression[] lefts = Kernel.Plain.Deserialize<Expression[]>(leftString);
            RelationalOperator @operator = operatorSelect.GetPostBackValue();
            Expression[] rights = rightExpressionSelect.GetPostBackValues();

            if (rights == null)
            {
                expression = null;
                return false;
            }

            Expression logicalLeft = RelationalExpression.Create(@operator, lefts[0], rights[0]),
                          logicalRight = RelationalExpression.Create(@operator, lefts[1], rights[1]);
            if (@operator == RelationalOperator.Eq)
            {
                expression = new AndExpression(logicalLeft, logicalRight);
            }
            else
            {
                expression = new OrExpression(logicalLeft, logicalRight);
            }
            return true;
        }
    }
}

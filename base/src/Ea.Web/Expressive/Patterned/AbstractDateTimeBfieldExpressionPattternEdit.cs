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
    abstract class AbstractDateTimeBfieldExpressionPattternEdit<TF> : AbstractExpressionPatternEdit<AbstractDateTimeBfieldExpressionPattern<TF>> where TF: AbstractDateTimeBfield
    {
        private Literal leftExpressionView;
        private HtmlInputString leftExpressionInput;
        private HtmlSelect<RelationalOperator> operatorSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            RelationalExpression relational = (RelationalExpression)Expression;
            RelationalOperator @operator = relational.GetRelationalOperator();
            Expression left = relational.Left;
            Expression right = relational.Right;
            VariableExpression.EnsureLeftVariable(ref left, ref right);

            // 左变量表达式
            leftExpressionInput.InitialValue = left.ToString();
            leftExpressionView.Value = VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, left);

            // 运算符
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Eq), RelationalOperator.Eq));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ne), RelationalOperator.Ne));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Lt), RelationalOperator.Lt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Le), RelationalOperator.Le));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Gt), RelationalOperator.Gt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ge), RelationalOperator.Ge));
            operatorSelect.InitialValue = @operator;
            operatorSelect.SortEnable = false;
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

            container.Add(CreateRightEdit());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract Control CreateRightEdit();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract Expression GetRightPostBackValue();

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
            Expression right = GetRightPostBackValue();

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

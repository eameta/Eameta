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
using Ea.Web.Data;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(ConditionalJoinExpressionPattern))]
    sealed class ConditionalJoinExpressionPatternEdit : AbstractExpressionPatternEdit<ConditionalJoinExpressionPattern>
    {
        private JoinSequenceView joinSequenceView;
        private ConditionEdit joinConditionEdit;
        private ConditionEdit conditionEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            ExpressionResource expressionResource = DataContext.Get<ExpressionResource>();
            DataItemResource queryDataItemResource = expressionResource.Queriables.First();
            Entity queryEntity = queryDataItemResource.GetSpec<Entity>();

            ConditionalJoinExpression conditionalJoinExpression = (ConditionalJoinExpression)Expression;

            string joinPrefix = conditionalJoinExpression.JoinPrefix.As<StringExpression>().Value;
            JoinSequence joinSequence = JoinSequence.Parse(RunningContext, queryEntity.Name, joinPrefix);

            joinSequenceView.Value = joinSequence;

            ExpressionResource joinExpressionResource = ConditionalJoinExpressionPattern.CreateExpressionResource4Condition(RunningContext, joinSequence.EndEntity.Name, EditExpressionResource);

            joinConditionEdit.EditExpressionResource = expressionResource;// joinExpressionResource;
            joinConditionEdit.InitialValue = conditionalJoinExpression.JoinCondition;

            conditionEdit.EditExpressionResource = expressionResource;// joinExpressionResource;
            conditionEdit.InitialValue = conditionalJoinExpression.Condition;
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

            joinSequenceView = new JoinSequenceView() { EndEntityIsShow = true }
                .AppendTo<JoinSequenceView>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            new HtmlLabel().SetContent("连接条件").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);
            joinConditionEdit = new ConditionEdit()
                .AppendTo<ConditionEdit>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            new HtmlLabel().SetContent("条件").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);
            conditionEdit = new ConditionEdit()
                .AppendTo<ConditionEdit>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            Expression joinCondition = joinConditionEdit.GetPostBackValue(TrueExpression.Instance);
            Expression condition = conditionEdit.GetPostBackValue(TrueExpression.Instance);

            expression = new ConditionalJoinExpression(((ConditionalJoinExpression)Expression).JoinPrefix.Value, joinCondition, condition);
            return true;
        }
    }
}

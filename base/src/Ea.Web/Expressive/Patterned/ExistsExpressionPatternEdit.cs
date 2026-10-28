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
using Ea.Authorization;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.Data;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Data;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(ExistsExpressionPattern))]
    sealed class ExistsExpressionPatternEdit : AbstractExpressionPatternEdit<ExistsExpressionPattern>
    {
        private BentityInput targetInput;
        private Control conditionLabel;
        private ConditionEdit conditionEdit;
        private HtmlSelect<bool> isNotEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            ExistsExpression existsExpression = (ExistsExpression)Expression;

            string targetEntityName = existsExpression.Target.As<StringExpression>().Value;
            targetInput.InitialValue = targetEntityName;
            targetEntityName = targetInput.GetCurrentValue();

            if (string.IsNullOrEmpty(targetEntityName))
            {
                conditionLabel.Visible = conditionEdit.Visible = false;
            }
            else
            {
                ExpressionResource expressionResource = ExistsExpressionPattern.CreateExpressionResource4Condition(RunningContext, targetEntityName, EditExpressionResource);
                conditionEdit.EditExpressionResource = expressionResource;
                conditionEdit.InitialValue = existsExpression.Condition;
                isNotEdit.InitialValue = existsExpression.IsNot is TrueExpression;
            }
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

            conditionLabel = new HtmlLabel().SetContent("在").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);
            conditionEdit = new ConditionEdit()
                .AppendTo<ConditionEdit>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            new HtmlLabel().SetContent("的记录").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);
            isNotEdit = new HtmlSelect<bool>()
                .AppendTo<HtmlSelect<bool>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            isNotEdit.AddOption(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.ExistNotExist, true), false);
            isNotEdit.AddOption(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.ExistNotExist, false), true);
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

            Expression condition = conditionEdit.GetPostBackValue(TrueExpression.Instance);

            expression = new ExistsExpression(targetEntityName, condition, isNotEdit.GetPostBackValue());
            return true;
        }
    }
}

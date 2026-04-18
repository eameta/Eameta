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
using Ea.Expressive;
using Ea.Web.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TP"></typeparam>
    /// <remarks>由于控件的标识可能随时发生变化，因此所有的输入控件都应设置为禁用回发值。</remarks>
    public abstract class AbstractExpressionPatternEdit<TP> : AbstractExpressionPatternEdit where TP: IExpressionPattern
    {
        private ExpressionResource editExpressionResource;
        private TP pattern;
        private Expression expression;

        private HtmlDiv formContainer;

        /// <summary>
        /// 
        /// </summary>
        protected HtmlDiv FormContainer
        {
            get { return formContainer; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionResource EditExpressionResource
        {
            get { return editExpressionResource; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected TP Pattern
        {
            get { return pattern; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected Expression Expression
        {
            get { return expression; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="_expression"></param>
        /// <param name="_pattern"></param>
        internal override void Set(ExpressionResource expressionResource, Expression _expression, IExpressionPattern _pattern)
        {
            editExpressionResource = expressionResource;
            expression = _expression;
            pattern = (TP)_pattern;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal sealed override void CreateChildControls()
        {
            Controls.Add(formContainer = new HtmlDiv());
            formContainer.AddCss(FormCssNames);
            CreateFormControls(formContainer.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual object[] FormCssNames
        {
            get { return new object[] {LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2}; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected abstract void CreateFormControls(ControlCollection container);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected abstract bool TryGetPostBackValue(out Expression expression);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Expression replacing;
            if (!TryGetPostBackValue(out replacing))
            {
                return;
            }

            Expression current = Expression;
            if (current.ToString() == replacing.ToString())
            {
                return;
            }

            DataContext.Get<List<ExpressionReplacement>>().Add(new ExpressionReplacement(current, replacing));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionPatternEdit: Control, INamingContainer
    {
        private int[] coordinates;

        /// <summary>
        /// 坐标
        /// </summary>
        public int[] Coordinates
        {
            get { return coordinates; }
            set { coordinates = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        internal abstract void Set(ExpressionResource expressionResource, Expression expression, IExpressionPattern pattern);
    }
}

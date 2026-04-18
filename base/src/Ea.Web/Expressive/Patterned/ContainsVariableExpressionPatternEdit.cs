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
    [Product(typeof(ContainsVariableExpressionPattern))]
    sealed class ContainsVariableExpressionPatternEdit : AbstractExpressionPatternEdit<ContainsVariableExpressionPattern>
    {
        private HtmlSelect<string> variableSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            ContainsVariableExpression containsVariableExpression = (ContainsVariableExpression)Expression;

            IEnumerator<DataItemResource> enumerator = EditExpressionResource.Variables.GetEnumerator();
            while (enumerator.MoveNext())
            {
                DataItemResource dir = enumerator.Current;
                string variableName = EditExpressionResource.GetAvailableAlias(dir) ?? dir.GlobalName;
                string displayName = dir.DisplayName.Get(RunningContext) ?? variableName;
                variableSelect.AddOption(displayName, variableName);
            }
            variableSelect.InitialValue = containsVariableExpression.VariableName.As<StringExpression>().Value;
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

            new HtmlLabel().SetContent("变量").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            variableSelect = new HtmlSelect<string>()
                .AppendTo<HtmlSelect<string>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);

            new HtmlLabel().SetContent("有值").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string variableName = variableSelect.GetPostBackValue();
            if (variableName == null)
            {
                expression = null;
                return false;
            }

            expression = new ContainsVariableExpression(variableName);
            return true;
        }
    }
}

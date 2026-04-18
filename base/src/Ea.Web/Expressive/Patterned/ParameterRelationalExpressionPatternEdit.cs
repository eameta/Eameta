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
    [Product(typeof(ParameterRelationalExpressionPattern))]
    sealed class ParameterRelationalExpressionPatternEdit : AbstractExpressionPatternEdit<ParameterRelationalExpressionPattern>
    {
        private HtmlSelect<string> parameterSelect;
        private HtmlSelect<RelationalOperator> operatorSelect;
        private ParameterRelationalExpressionRightShortcutSelect rightShortcutSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            RelationalExpression relationalExpression = (RelationalExpression)Expression;
            ParameterExpression parameterExpression;
            Expression valueExpression;
            Parse(relationalExpression, out parameterExpression, out valueExpression);

            foreach (IParameter parameter in EditExpressionResource.Parameters)
            {
                string displayName = parameter.GetDisplayName(RunningContext) ?? parameter.FriendlyName ?? parameter.Name;
                ControlDataItem<string> option = new ControlDataItem<string>(displayName, parameter.Name, parameter.IsGlobal ? "全局参数" : "局部参数");
                option.Subtext = GetString(parameter.Type);
                parameterSelect.Options.Add(option);
            }
            parameterSelect.InitialValue = parameterExpression.Name;

            operatorSelect.InitialValue = relationalExpression.GetRelationalOperator();

            rightShortcutSelect.DataType = EditExpressionResource.Parameters.Get(RunningContext, parameterExpression.Name).Type;
            rightShortcutSelect.EditExpressionResource = EditExpressionResource;
            rightShortcutSelect.InitialValue = valueExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relationalExpression"></param>
        /// <param name="parameterExpression"></param>
        /// <param name="valueExpression"></param>
        internal static void Parse(RelationalExpression relationalExpression, out ParameterExpression parameterExpression, out Expression valueExpression)
        {
            if (relationalExpression.Left is ParameterExpression)
            {
                parameterExpression = (ParameterExpression)relationalExpression.Left;
                valueExpression = relationalExpression.Right;
            }
            else
            {
                parameterExpression = (ParameterExpression)relationalExpression.Right;
                valueExpression = relationalExpression.Left;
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

            parameterSelect = new HtmlSelect<string>()
                .AppendTo<HtmlSelect<string>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            parameterSelect.LiveSearch = true;

            operatorSelect = new HtmlSelect<RelationalOperator>()
                .AppendTo<HtmlSelect<RelationalOperator>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            operatorSelect.NonselectOptionEnable = false;
            operatorSelect.PostBackValueEnable = false;
            operatorSelect.AddCss(FormCssName.FormSelect, ConditionEditPageCssName.Operator);
            operatorSelect.EnhancePluginEnable = false;
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Eq), RelationalOperator.Eq));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ne), RelationalOperator.Ne));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Lt), RelationalOperator.Lt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Le), RelationalOperator.Le));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Gt), RelationalOperator.Gt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ge), RelationalOperator.Ge));

            formInline.Controls.Add(rightShortcutSelect = new ParameterRelationalExpressionRightShortcutSelect());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string parameterName = parameterSelect.GetPostBackValue();
            if (parameterName == null)
            {
                expression = null;
                return false;
            }

            Expression value = rightShortcutSelect.GetPostBackValue();
            if (value == null)
            {
                expression = null;
                return false;
            }

            RelationalOperator relationalOperator = operatorSelect.GetPostBackValue();
            expression = RelationalExpression.Create(relationalOperator, new ParameterExpression(parameterName), value);
            return true;
        }
    }
}

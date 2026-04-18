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
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractDecimalBfieldExpressionShortcutSelect<TF> : AbstractFieldBfieldExpressionShortcutSelect<TF> where TF: AbstractDecimalBfield
    {
        private AbstractHtmlElementControl valueContainer;
        private HtmlInputDecimal valueInput;

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateOthers()
        {
            base.CreateOthers();

            Controls.Add(valueContainer = Create<HtmlDiv>(valueInput = new HtmlInputDecimal()).AddCss(LayoutCssName.ColAuto));
            valueInput.IsShowClientId = true;
            valueContainer.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (InitialValue is DecimalExpression decimal1)
            {
                valueInput.InitialValue = decimal1.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetAdvancedOptionValue()
        {
            if (InitialValue is DecimalExpression)
            {
                return "##";
            }
            return base.GetAdvancedOptionValue();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        protected override void AddAdvancedOptionElement(IList<(ControlDataItem<string>, string)> map)
        {
            base.AddAdvancedOptionElement(map);
            map.Add((new ControlDataItem<string>("指定值", "##", "高级"), valueContainer.ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected override string GetPostBackValue(string expressionString)
        {
            if (expressionString == "##")
            {
                return new DecimalExpression(valueInput.GetPostBackValue()).ToString();
            }
            return base.GetPostBackValue(expressionString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);
            expressions.Add(new UsualExpression(GetString(UsualText.Zero), new DecimalExpression(decimal.Zero)));
            expressions.Add(new UsualExpression(GetString(UsualText.Max), new DecimalExpression(decimal.MaxValue)));
            expressions.Add(new UsualExpression(GetString(UsualText.Min), new DecimalExpression(decimal.MinValue)));
        }
    }
}

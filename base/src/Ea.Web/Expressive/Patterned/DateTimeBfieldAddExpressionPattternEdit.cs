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
    [Product(typeof(DateTimeBfieldAddExpressionPattern))]
    sealed class DateTimeBfieldAddExpressionPattternEdit : AbstractDateTimeBfieldExpressionPattternEdit<AbstractDateTimeBfield>
    {
        PartSelect partSelect;
        Int32ExpressionShortcutSelect numberEdit;
        DateTimeExpressionShortcutSelect dateEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            RelationalExpression relational = (RelationalExpression)Expression;
            DateAddExpression right = (DateAddExpression)relational.Right;

            partSelect.InitialValue = right.Part;
            numberEdit.EditExpressionResource = EditExpressionResource;
            numberEdit.InitialValue = right.Number;
            dateEdit.EditExpressionResource = EditExpressionResource;
            dateEdit.InitialValue = right.DateTime;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Control CreateRightEdit()
        {
            partSelect = new PartSelect();
            numberEdit = new Int32ExpressionShortcutSelect();
            dateEdit = new DateTimeExpressionShortcutSelect();

            return Create<Control>(
                dateEdit.AddCss(LayoutCssName.ColAuto),
                Create<HtmlDiv>().SetContent(GetString(ArithmeticOperator.Add)).AddCss(LayoutCssName.ColAuto),
                Create<HtmlDiv>(numberEdit).AddCss(LayoutCssName.ColAuto),
                Create<HtmlDiv>(partSelect).AddCss(LayoutCssName.ColAuto));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetRightPostBackValue()
        {
            return new DateAddExpression( partSelect.GetPostBackValue(), numberEdit.GetPostBackValue(), dateEdit.GetPostBackValue());
        }

        /// <summary>
        /// 
        /// </summary>
        private class PartSelect: AbstractHtmlSelect<Expression>
        {
            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                SortEnable = false;

                AddOption(GetString(DateTimePrecise.Day), ValueExpression.Create("day"));
                AddOption(GetString(DateTimePrecise.Hour), ValueExpression.Create("hour"));
                AddOption(GetString(DateTimePrecise.Minute), ValueExpression.Create("minute"));
                AddOption(GetString(DateTimePrecise.Second), ValueExpression.Create("second"));
                AddOption(GetString(UsualText.Week), ValueExpression.Create("week"));
                AddOption(GetString(DateTimePrecise.Month), ValueExpression.Create("month"));
                AddOption(GetString(DateTimePrecise.Year), ValueExpression.Create("year"));
            }
        }
    }
}

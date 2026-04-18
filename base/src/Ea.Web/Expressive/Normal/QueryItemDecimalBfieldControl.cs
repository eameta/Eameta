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

using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d2b98203-10e8-47df-9ae8-7a14f38f7d18")] //0382b9d2e810df479ae87a14f38f7d18
    [Product(typeof(AbstractDecimalBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemDecimalBfieldControl: QueryItemBfieldControl
    {
        readonly HtmlInputDecimal begin;
        readonly HtmlInputDecimal end;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemDecimalBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup)
                .AppendTo<HtmlDiv>(Body);

            inputGroup.Controls.Add(begin = new HtmlInputDecimal() { EmptyInputEnable = true, EmptyInputValue = decimal.MinValue, InitialValue = decimal.MinValue });
            new HtmlSpan().SetContent("-").AddCss(InputGroupCssName.InputGroupText).AppendTo(inputGroup.Controls);
            inputGroup.Controls.Add(end = new HtmlInputDecimal() { EmptyInputEnable = true, EmptyInputValue = decimal.MaxValue, InitialValue = decimal.MaxValue });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            Expression condition = null;
            decimal beginValue;
            if (begin.TryGetPostBackValue(out beginValue) && beginValue > decimal.MinValue)
            {
                condition = new GeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(beginValue));
            }

            decimal endValue;
            if (end.TryGetPostBackValue(out endValue) && endValue < decimal.MaxValue)
            {
                condition = Expression.And(condition, new LeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(endValue)));
            }

            return condition;
        }
    }
}

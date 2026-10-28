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
using Ea.Data.Expressive.Normal;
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
    [GuidAttribute("d3b98203-0339-4344-be85-04d62e07d0df")] //0382b9d339034443be8504d62e07d0df
    [Product(typeof(AbstractInt32Bfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemInt32BfieldControl : AbstractQueryItemIntegerBfieldControl
    {
        readonly HtmlInputInt32 begin;
        readonly HtmlSpan splitter;
        readonly HtmlInputInt32 end;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemInt32BfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup)
                .AppendTo<HtmlDiv>(Body);

            inputGroup.Controls.Add(begin = new HtmlInputInt32() { EmptyInputEnable = true, EmptyInputValue = int.MinValue, InitialValue = int.MinValue });
            splitter = new HtmlSpan().SetContent("-").AddCss(InputGroupCssName.InputGroupText).AppendTo<HtmlSpan>(inputGroup.Controls);
            inputGroup.Controls.Add(end = new HtmlInputInt32() { EmptyInputEnable = true, EmptyInputValue = int.MaxValue, InitialValue = int.MaxValue });
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (GetQueryType() == IntegerQueryType.Point)
            {
                splitter.Visible = false;
                end.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            EntityField field = QueryItemBfield.Bfield.As<AbstractInt32Bfield>().EntityField;

            Expression condition = null;
            if (GetQueryType() == IntegerQueryType.Point)
            {
                if (begin.TryGetPostBackValue(out int beginValue) && beginValue > int.MinValue)
                {
                    condition = new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(beginValue));
                }
            }
            else
            {
                if (begin.TryGetPostBackValue(out int beginValue) && beginValue > int.MinValue)
                {
                    condition = new GeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(beginValue));
                }

                if (end.TryGetPostBackValue(out int endValue) && endValue < int.MaxValue)
                {
                    condition = Expression.And(condition, new LeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(endValue)));
                }
            }

            return condition;
        }
    }
}

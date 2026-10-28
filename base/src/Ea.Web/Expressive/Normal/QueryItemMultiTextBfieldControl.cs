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
    [GuidAttribute("7ad39b03-11f6-4dbc-9535-280bceed9f37")] //039bd37af611bc4d9535280bceed9f37
    [Product(typeof(MultiTextBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemMultiTextBfieldControl : QueryItemBfieldControl
    {
        readonly HtmlSelect<int> select;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemMultiTextBfieldControl()
        {
            Body.Add(select = new HtmlSelect<int>() { Multiple = true, DefaultCssNameEnable = false });
            select.AddCss(BorderCssName.Border, BorderCssName.Rounded);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!Inline)
            {
                select.AddCss(SizingCssName.W100);
            }

            MultiTextBfield bfield = QueryItemBfield.Bfield.As<MultiTextBfield>();
            select.NonselectOptionText = GetString(UsualText.NotTakenBrackets);

            /*
            foreach (object item in EnumUtil.GetValuesOrSingleValues(bfield.EnumType))
            {
                select.AddOption(GetString(item) ?? item.ToString(), (int)item);
            }*/

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(select).Append(".selectpicker();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            int[] values;
            if (!select.TryGetPostBackValue(out values) || values.Length == 0)
            {
                return null;
            }

            if (values.Length == 1)
            {
                return new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(values[0]));
            }
            else
            {
                return new InExpression(QueryItemBfield.Variables[0], values);
            }
        }
    }
}

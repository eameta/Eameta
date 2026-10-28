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

using Ea.Web.Css;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Other)]
    [XmlSerializable]
    [GuidAttribute("b4d77403-3d61-4145-a23d-355d8ef9c0c4")] //0374d7b4613d4541a23d355d8ef9c0c4
    public sealed class InbuiltCss: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public InbuiltCss()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="css"></param>
        public InbuiltCss(string css)
        {
            Css = css;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Css
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (String.IsNullOrEmpty(Css))
            {
                return;
            }

            JavascriptBuilder js = new JavascriptBuilder(AbstractHtmlElementControl.STYLE_JS_MIN)
                .Append("(")
                .Append(System.Text.Json.JsonSerializer.Serialize(CssMin.Minify(Css)))
                .Append(");");
            writer.RenderInbuiltScript(js.ToString(), useCurrentScript: true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            if (String.IsNullOrEmpty(Css))
            {
                return;
            }

            writer.TryAddNonce();
            writer.RenderBeginTag(HtmlTag.Style);
            writer.WriteLine(CssMin.Minify(Css));
            writer.RenderEndTag();
        }
    }
}

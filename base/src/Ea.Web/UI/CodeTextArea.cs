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

using Ea.Net;
using Ea.Web.Css;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 代码编辑控件
    /// </summary>
    public class CodeTextArea : AbstractHtmlTextAreaValue<string>
    {
        /// <summary>
        /// 代码语言
        /// </summary>
        [XmlIgnoreValue(CodeLanguage.Html)]
        public CodeLanguage CodeLanguage
        {
            get;
            set;
        } = CodeLanguage.Html;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void OnCssNameCreated(CssName value)
        {
            // 不加默认样式
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId { get => false; set => base.IsShowClientId = value; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, CssName.Execute(RunningContext, this));
            writer.AddAttribute(HtmlAttribute.Id, ClientId);
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            IsShowClientId = false;
            AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            base.Render(writer);

            string pathBase = Request.PathBase;
            string codeLanguage = CodeLanguage.ToString().ToLower();
            writer.RenderInbuiltScript($@"
import {{ {codeLanguage}Editor }} from '{pathBase}/codemirror6/{codeLanguage}-editor.js';
const editor = {codeLanguage}Editor( document.getElementById('{ClientId}'), '{JsUtil.Escape(InitialValue)}');
let funName = Ea.uniqueId();
window[funName] = function () {{
 $(""textarea[name='{UniqueId}']"").val(editor.state.doc.toString());
 return true;
}};
Ea.Pages.bindSubmitEvent('{ClientId}', funName);
", true);
        }
    }
}

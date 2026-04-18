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
using Ea.Json;
using Ea.Net;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class HtmlEditor : AbstractHtmlElementControl, IControlHeight
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlEditor()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        public HtmlEditor(DataResourceCreatingType dataResourceCreatingType)
            : base(HtmlTag.Div, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsShowClientId
        {
            get { return true; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            CssName.Add(HtmlEditorCssName.Editor);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonDictionary options = new JsonDictionary();
            PrepareOptions(options);

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".htmlEditor(").Append(options).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        protected virtual void PrepareOptions(JsonDictionary options)
        {
            JsonArray styleSheets = new JsonArray();
            PrepareStyleSheets(styleSheets);
            if (styleSheets.Count > 0)
            {
                options.Add("styleSheets", styleSheets);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="styleSheets"></param>
        protected virtual void PrepareStyleSheets(JsonArray styleSheets)
        {
            GlobalCss globalCss = Service<ICssService>().GlobalCss;
            styleSheets.Add(UrlBuilder.Create<GetGlobalCss>(Kernel).Add(globalCss.Hash, null).ToAbsoluteUrl(RunningContext, Request));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // Toolbar
            writer.AddAttribute(HtmlAttribute.Class, "htmleditor-toolbar");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            // edit
            writer.AddAttribute(HtmlAttribute.Class, "htmleditor-edit");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Name, UniqueId);
            writer.RenderBeginTag(HtmlTag.Textarea);
            if (!string.IsNullOrEmpty(InitialValue))
            {
                HttpUtil.HtmlEncode(InitialValue, writer);
            }
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetPostBackValue()
        {
            return Request.Form.Get<string>(UniqueId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out string value)
        {
            return Request.Form.TryGet(UniqueId, out value);
        }
    }
}
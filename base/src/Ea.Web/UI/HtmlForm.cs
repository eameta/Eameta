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

using Ea.Json;
using Ea.Net;
using Ea.Web.Responsive;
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
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Form)]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("afd77403-ac1b-4ad9-9b07-18a56118a148")] //0374d7af1bacd94a9b0718a56118a148
    public sealed class HtmlForm : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string EVENT_INPUT_NAME = "__EVENT";

        /// <summary>
        /// 
        /// </summary>
        public const string CSRF_INPUT_NAME = "CSRF__TOKEN";

        /// <summary>
        /// 
        /// </summary>
        public HtmlForm()
            : base( HtmlTag.Form )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public FormType Type
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为页面级表单
        /// </summary>
        [XmlIgnore]
        public bool IsPage
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            if (IsPage)
            {
                attributes.Add("ea-page-form", null);
            }
            attributes.Add("action", Request.UnrewritedUrl);
            attributes.Add("method", "post");
            attributes.Add("autocomplete", "off");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);

            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.HIDDEN);
            writer.AddAttribute(HtmlAttribute.Name, CSRF_INPUT_NAME);
            writer.AddAttribute(HtmlAttribute.Id, CSRF_INPUT_NAME);
            writer.AddAttribute(HtmlAttribute.Value, Form.NullableGetString(CSRF_INPUT_NAME) ?? Closest<PageMain>().CsrfToken);
            writer.RenderBeginTag(HtmlTag.Input);
            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.HIDDEN);
            writer.AddAttribute(HtmlAttribute.Name, EVENT_INPUT_NAME);
            writer.AddAttribute(HtmlAttribute.Id, EVENT_INPUT_NAME);
            writer.RenderBeginTag(HtmlTag.Input);
            writer.RenderEndTag();
        }
    }
}

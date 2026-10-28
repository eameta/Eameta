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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [DataItemResourceRequirement(typeof(PaginationOptions))]
    [GuidAttribute("bbd77403-15bd-4058-9703-7c07031df799")] //0374d7bbbd15584097037c07031df799
    public sealed class PaginationSetSize: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public PaginationSetSize()
            : base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Controls.Count == 0)
            {
                WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
                SetContent(Formatter.String(Kernel, UsualTextTemplate.PageSize0, pagingInfo.Size));
            }

            PaginationOptions options = DataContext.Get<PaginationOptions>();
            Attributes.Add("data-bs-toggle", "dropdown");
            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder("new bootstrap.Dropdown(document.getElementById(").String(ClientId).Append("));"));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            if (Controls.Count == 0)
            {
                SetContent(Formatter.String(Kernel, UsualTextTemplate.PageSize0, "n"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);

            if (IsDesigningControl)
            {
                return;
            }

            PaginationOptions options = DataContext.Get<PaginationOptions>();
            writer.AddAttribute(HtmlAttribute.Class, "dropdown-menu");
            writer.RenderBeginTag(HtmlTag.Ul);

            RenderItem(writer, options, 20);
            RenderItem(writer, options, 50);
            RenderItem(writer, options, 100);
            RenderItem(writer, options, 0);

            // ul
            writer.RenderEndTag();
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        /// <param name="size"></param>
        private void RenderItem(HtmlWriter writer, PaginationOptions options, int size)
        {
            writer.RenderBeginTag(HtmlTag.Li);
            if (size == 0)
            {
                writer.AddAttribute(HtmlAttribute.Onclick,
                    new JavascriptBuilder(options.VariableName)
                    .Append(".s").LeftBracket().RightBracket().ToString());
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Onclick,
                    new JavascriptBuilder(options.VariableName)
                    .Append(".to").LeftBracket().Append(size.ToString()).RightBracket().ToString());
            }
            writer.AddAttribute(HtmlAttribute.Class, "dropdown-item");
            writer.RenderBeginTag(HtmlTag.Span);
            if (size == 0)
            {
                writer.Write(Formatter.String(Kernel, UsualTextTemplate.PageSize0, "N"));
            }
            else
            {
                writer.Write(Formatter.String(Kernel, UsualTextTemplate.PageSize0, size));
            }
            // </span>
            writer.RenderEndTag();

            // </li>
            writer.RenderEndTag();
        }
    }
}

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
using Ea.Web.Iconic;
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Ul)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("e4878303-b96d-4217-935b-8fda9ce0b35d")] //038387e46db91742935b8fda9ce0b35d
    public sealed class MdiRegionNav: AbstractHtmlElementControl
    {
        readonly Repeater repeater;

        /// <summary>
        /// 
        /// </summary>
        public MdiRegionNav(): base(HtmlTag.Ul)
        {
            Controls.Add(repeater = new Repeater());
            repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        private void Repeater_ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);
            new NavItem().AddCss(NavCssName.NavItem).AppendTo(repeaterItem.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MdiControllerOptions options = DataContext.Get<MdiControllerOptions>();
            Script.RegisterAfterJs(new JavascriptBuilder("new Ea.Mdi.RegionNav(")
                .Append(options.Center)
                .CommaString(ClientId)
                .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class NavItem: AbstractHtmlElementControl
        {
            /// <summary>
            /// 
            /// </summary>
            public NavItem() : base(HtmlTag.Li)
            {
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="writer"></param>
            protected override void RenderChildren(HtmlWriter writer)
            {
                if (IsDesigningControl)
                {
                    base.Render(writer);
                    return;
                }

                MenuRegionInstance menuRegionInstance = DataContext.Get<MenuRegionInstance>();
                RenderMenuItem(menuRegionInstance, writer);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="menuRegionInstance"></param>
            /// <param name="writer"></param>
            private void RenderMenuItem(MenuRegionInstance menuRegionInstance, HtmlWriter writer)
            {
                // <a />
                writer.AddAttribute(HtmlAttribute.Class, "nav-link");
                writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                writer.AddAttribute("ea-region", menuRegionInstance.Item.Id.ToString());
                writer.RenderBeginTag(HtmlTag.A);

                // icon
                writer.AddAttribute(HtmlAttribute.Class, "menu-icon");
                writer.RenderBeginTag(HtmlTag.Span);
                Icon icon;
                if (menuRegionInstance.IconKey != null && Service<IIconService>().TryGet(menuRegionInstance.IconKey, out icon))
                {
                    writer.AddAttribute(HtmlAttribute.Class, "icon");
                    writer.RenderBeginTag(HtmlTag.I);
                    writer.Write(icon.GetHtml());
                    writer.RenderEndTag();
                }
                // </span>
                writer.RenderEndTag();

                // text
                writer.AddAttribute(HtmlAttribute.Class, "menu-text");
                writer.RenderBeginTag(HtmlTag.Span);
                if (!String.IsNullOrEmpty(menuRegionInstance.AheadHtml))
                {
                    writer.Write(menuRegionInstance.AheadHtml);
                }

                if (String.IsNullOrEmpty(menuRegionInstance.DisplayName))
                {
                    writer.Write("&nbsp;");
                }
                else
                {
                    HttpUtil.HtmlEncode(menuRegionInstance.DisplayName, writer);
                }
                // </span>
                writer.RenderEndTag();

                // </a>
                writer.RenderEndTag();
            }
        }
    }
}

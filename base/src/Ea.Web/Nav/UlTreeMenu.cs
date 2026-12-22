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
using Ea.Net;
using Ea.Web.Iconic;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [HtmlTag(HtmlTag.Ul)]
    [GuidAttribute("41d77403-ed39-4c84-bfa5-fee279486684")] //0374d74139ed844cbfa5fee279486684
    public sealed class UlTreeMenu: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public UlTreeMenu()
            : base(HtmlTag.Ul)
        {
        }

        /// <summary>
        /// MDI窗口打开方式
        /// </summary>
        public MdiOpenMethod MdiOpenMethod
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".ulTreeView();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {

                // 呈现两个一级菜单项，以便于设计
                writer.RenderBeginTag(HtmlTag.Li);
                writer.RenderBeginTag(HtmlTag.A);

                writer.AddAttribute(HtmlAttribute.Class, "menu-text");
                writer.RenderBeginTag(HtmlTag.Span);
                HttpUtil.HtmlEncode("示范菜单一", writer);
                writer.RenderEndTag();

                writer.RenderEndTag();
                writer.RenderEndTag();

                writer.RenderBeginTag(HtmlTag.Li);
                writer.RenderBeginTag(HtmlTag.A);

                writer.AddAttribute(HtmlAttribute.Class, "menu-text");
                writer.RenderBeginTag(HtmlTag.Span);
                HttpUtil.HtmlEncode("示范菜单二", writer);
                writer.RenderEndTag();

                writer.RenderEndTag();
                writer.RenderEndTag();
                return;
            }

            MenuRegionInstance instance = DataContext.Get<MenuRegionInstance>();
            IMenuRender menuRender = IsDesigningControl ? null : DataContext.Get<IMenuRender>();
            foreach (MenuItemInstance menuItemInstance in instance.Children)
            {
                RenderMenuItem(menuItemInstance, 2, menuRender, writer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="menuItemInstance"></param>
        /// <param name="level"></param>
        /// <param name="menuRender"></param>
        /// <param name="writer"></param>
        private void RenderMenuItem(MenuItemInstance menuItemInstance, int level, IMenuRender menuRender, HtmlWriter writer)
        {
            // 目录节点（含下级菜单）标记 dir，供收缩态浮层及菜单收起逻辑识别
            if (menuItemInstance.HasChild)
            {
                writer.AddAttribute(HtmlAttribute.Class, "dir");
            }
            writer.RenderBeginTag(HtmlTag.Li);

            // <a />
            if (menuItemInstance.HasChild)
            {
                writer.AddAttribute(HtmlAttribute.Class, "dir");
            }
            if (IsDesigningControl)
            {
                writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            }
            else
            {
                if (menuRender != null)
                {
                    menuRender.BeforeRenderHyperlink(RunningContext, menuItemInstance, writer);
                }
            }
            writer.RenderBeginTag(HtmlTag.A);

            // icon
            writer.AddAttribute(HtmlAttribute.Class, "menu-icon");
            writer.RenderBeginTag(HtmlTag.Span);
            Icon icon;
            if (menuItemInstance.IconKey != null && Service<IIconService>().TryGet(menuItemInstance.IconKey, out icon))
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
            if (!String.IsNullOrEmpty(menuItemInstance.AheadHtml))
            {
                writer.Write(menuItemInstance.AheadHtml);
            }

            if (String.IsNullOrEmpty(menuItemInstance.DisplayName))
            {
                writer.Write("&nbsp;");
            }
            else
            {
                HttpUtil.HtmlEncode(menuItemInstance.DisplayName, writer);
            }
            // </span>
            writer.RenderEndTag();

            // text-short
            writer.AddAttribute(HtmlAttribute.Class, "menu-text-short");
            writer.RenderBeginTag(HtmlTag.Span);
            string displayShortName = menuItemInstance.DisplayShortName ?? menuItemInstance.DisplayName;
            if (String.IsNullOrEmpty(displayShortName))
            {
                writer.Write("&nbsp;");
            }
            else
            {
                HttpUtil.HtmlEncode(displayShortName, writer);
            }
            // </span>
            writer.RenderEndTag();

            // </a>
            writer.RenderEndTag();

            // 继续呈现子菜单
            if (menuItemInstance.HasChild)
            {
                writer.AddAttribute(HtmlAttribute.Class, String.Concat("level", level));
                writer.RenderBeginTag(HtmlTag.Ul);

                foreach (MenuItemInstance child in menuItemInstance.Children)
                {
                    RenderMenuItem(child, level + 1, menuRender, writer);
                }

                // </ul>
                writer.RenderEndTag();
            }

            // </li>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(UlTreeMenuCssName.Normal);
        }
    }
}

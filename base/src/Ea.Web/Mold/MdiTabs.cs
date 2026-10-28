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
using Ea.Json;
using Ea.Web.Iconic;
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable(IgnoreProperties = new string[]{ nameof(IsShowClientId) })]
    [GuidAttribute("0ad77403-6395-4740-90ec-506d6d682897")] //0374d70a9563404790ec506d6d682897
    [ControlTag(ControlTag.Scaffolding)]
    public sealed class MdiTabs: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiTabs()
            : base(HtmlTag.Div)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MdiControllerOptions options = DataContext.Get<MdiControllerOptions>();
            MenuRegionInstance mri = DataContext.Get<MenuRegionInstance>();

            JsonObject tabsOptions = new JsonObject()
                .AddValue("region", mri.Item.Id.ToString());
            IconKey iconKey = ((IMenuRegion)mri.Item).StartIconKey;
            Icon icon;
            if (iconKey != null && Service<IIconService>().TryGet(iconKey, out icon))
            {
                tabsOptions.AddValue("startIcon", icon.GetHtml());
            }

            JavascriptBuilder jsBuilder = new JavascriptBuilder("new Ea.Mdi.Tabs(")
                .Append(options.Center)
                // rootContainer
                .CommaString(ClientId)
                // options
                .Comma(tabsOptions)
                .Append(");");
            Script.RegisterAfterJs(jsBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // 桌面图标
            writer.AddAttribute(HtmlAttribute.Class, "tab home");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            // 向左滚动
            writer.AddAttribute(HtmlAttribute.Class, "control-left");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            // 工具栏
            writer.AddAttribute(HtmlAttribute.Class, "toolbar");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            // 向右滚动
            writer.AddAttribute(HtmlAttribute.Class, "control-right");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            // 标签容器
            writer.AddAttribute(HtmlAttribute.Class, "tabs");
            writer.RenderBeginTag(HtmlTag.Div);

            // 标签滚动容器
            writer.AddAttribute(HtmlAttribute.Class, "tabs-scrollable");
            writer.RenderBeginTag(HtmlTag.Div);

            // 标签Ul
            writer.RenderBeginTag(HtmlTag.Ul);
            // </ul>
            writer.RenderEndTag();

            // </div>
            writer.RenderEndTag();

            // </div>
            writer.RenderEndTag();
        }
    }
}

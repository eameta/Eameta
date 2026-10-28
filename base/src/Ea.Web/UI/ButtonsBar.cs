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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 普通按钮条（一般是操作按钮区）
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    //[GuidAttribute("87e06f03-28af-4cdc-9ea8-1b1b90ad61df")] //036fe087af28dc4c9ea81b1b90ad61df
    [GuidAttribute("30326d03-5450-45f6-81fc-c5d5e4e14eee")] //036d32305054f64581fcc5d5e4e14eee
    public sealed class ButtonsBar : AbstractHtmlElementControl
    {
        private readonly Control leftContainer;
        private readonly Control rightContainer;

        /// <summary>
        /// 普通按钮条（一般是操作按钮区）
        /// </summary>
        public ButtonsBar()
            : base(HtmlTag.Div)
        {
            Controls.Add(leftContainer = new Control());
            Controls.Add(rightContainer = new Control());
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlCollection Left
        {
            get { return leftContainer.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlCollection Right
        {
            get { return rightContainer.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "left");
            writer.RenderBeginTag(HtmlTag.Div);
            leftContainer.RenderControl(writer);
            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Class, "right");
            writer.RenderBeginTag(HtmlTag.Div);
            rightContainer.RenderControl(writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public ButtonsBar AddToLeft(params Control[] controls)
        {
            Left.Add(controls);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public ButtonsBar AddToRight(params Control[] controls)
        {
            Right.Add(controls);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            AddCss(ButtonsBarCssName.Base);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static ButtonsBar Create()
        {
            return new ButtonsBar().AddCss(ButtonsBarCssName.Base).As<ButtonsBar>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static ButtonsBar CreateTop()
        {
            return new ButtonsBar().AddCss(ButtonsBarCssName.Base, ButtonsBarCssName.Top).As<ButtonsBar>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static ButtonsBar CreateBottom()
        {
            return new ButtonsBar().AddCss(ButtonsBarCssName.Base, ButtonsBarCssName.Bottom).As<ButtonsBar>();
        }
    }
}

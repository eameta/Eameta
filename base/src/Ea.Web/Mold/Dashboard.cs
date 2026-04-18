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

using Ea.Data.Graphic;
using Ea.Json;
using Ea.Web.Css;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 大屏页面
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [Children(typeof(DashboardPanel), false)]
    [ResponderExtension(typeof(DashboardResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("6c859d03-4857-4265-a26c-0c1f4fcaeb20")] //039d856c57486542a26c0c1f4fcaeb20
    public sealed class Dashboard : AbstractDesignablePageControl<DashboardResponderExtension>
    {
        /// <summary>
        /// 宽度
        /// </summary>
        public int Width
        {
            get;
            set;
        }

        /// <summary>
        /// 高度
        /// </summary>
        public int Height
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private int GetWidth()
        {
            if (Width < 800)
            {
                return 800;
            }
            return Width;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private int GetHeight()
        {
            if (Height < 600)
            {
                return 600;
            }
            return Height;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(HtmlImg))]
        public string BackgroundImgSrc
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string BackgroundColor
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetBackgroundColor()
        {
            if (string.IsNullOrEmpty(BackgroundColor))
            {
                // 深蓝科技色（最常用） #0A192F
                // 海军蓝（政务 / 企业大屏常用）#165DFF
                // 深空蓝（3D 大屏背景）#001E3C
                return "#0A192F";
            }
            return BackgroundColor;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderStart(HtmlWriter writer)
        {
            int width = GetWidth();
            decimal remVw = 1600m / width;
            string css = @$"html{{
  font-size: {remVw}vw;
}}";
            writer.RenderInbuiltStyle(css);


            writer.AddAttribute(HtmlAttribute.Class, CssName.ToString(RunningContext, DashboardCssName.Page));
            if (IsDesigningControl)
            {
                // 设计时按px
                writer.AddStyleAttribute(HtmlStyle.Width, $"{width}px");
                writer.AddStyleAttribute(HtmlStyle.Height, $"{GetHeight()}px");
            }
            // 背景
            if (string.IsNullOrEmpty(BackgroundImgSrc))
            {
                writer.AddStyleAttribute(HtmlStyle.BackgroundColor, GetBackgroundColor());
            }
            else
            {
                string src = Request.ResolveUrl(RunningContext, BackgroundImgSrc);
                writer.AddStyleAttribute("background", $"url(\"{src}\") 0% 0% / 100% 100% {GetBackgroundColor()}");
            }

            writer.RenderBeginTag(HtmlTag.Div);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            RenderStart(writer);
            try
            {
                base.Render(writer);
            }
            finally
            {
                writer.RenderEndTag();
            }

            if (IsDesigningControl && DataResource.Items.Contains<PresenceDesignerScreenInfo>()
                && DataResource.Items.Get<PresenceDesignerScreenInfo>(string.Empty).ContainsSpec<PresenceDesignerScreenInfo>())
            {
                PresenceDesignerScreenInfo pdsi = DataResource.Items.Get<PresenceDesignerScreenInfo>(string.Empty).GetSpec<PresenceDesignerScreenInfo>();                
                JavascriptBuilder js = new JavascriptBuilder("$(function(){Ea.Design.Presence.Dashboard(")
                    .Append(pdsi.ClientId)
                    .Append(");});");
                writer.RenderInbuiltScript(js.ToString());
            }
        }
    }
}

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
using Ea.Globalization;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// MDI页面的页头
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b7d77403-6c5e-4101-9763-b1b85ba20273")] //0374d7b75e6c01419763b1b85ba20273
    public sealed class MdiHead: AbstractHtmlElementControl
    {
        private readonly Control leftContainer;
        private readonly Control rightContainer;

        /// <summary>
        /// MDI页面的页头
        /// </summary>
        public MdiHead()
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
        /// <returns></returns>
        private string GetTitle()
        {
            if (IsDesigningControl)
            {
                return Responder.GetPageTitle(RunningContext);
            }

            return PageTitle;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetSubtitle()
        {
            if (IsDesigningControl)
            {
                return null;
            }

            return PageSubtitle;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "title");
            writer.RenderBeginTag(HtmlTag.Div);

            const int SUBTITLE_MAX_LENGTH = 30;

            if (leftContainer.Controls.Count == 0)
            {
                writer.RenderBeginTag(HtmlTag.H2);
                // 页面主标题
                HttpUtil.HtmlEncode(GetTitle(), writer);
                // 页面副标题
                string subtitle = GetSubtitle();
                if (!String.IsNullOrEmpty(subtitle))
                {
                    string text = subtitle;
                    string title = null;
                    if (text.Length > SUBTITLE_MAX_LENGTH)
                    {
                        title = subtitle;
                        text = Formatter.Ellipsis(subtitle, SUBTITLE_MAX_LENGTH);
                    }

                    if (title != null)
                    {
                        writer.AddAttribute(HtmlAttribute.Title, title);
                    }
                    writer.RenderBeginTag(HtmlTag.Small);
                    HttpUtil.HtmlEncode(text, writer);
                    writer.RenderEndTag();
                }
                writer.RenderEndTag();
            }
            else
            {
                leftContainer.RenderControl(writer);
            }

            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Class, "right");
            writer.RenderBeginTag(HtmlTag.Div);
            rightContainer.RenderControl(writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(MdiHeadCssName.Default, SpacingCssName.MB3);
        }
    }
}

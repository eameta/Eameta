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
using Ea.Web.Css;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页签页
    /// </summary>
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [XmlSerializable]
    [GuidAttribute("c1d77403-f470-4264-b5e2-d37a73b726f9")] //0374d7c170f46442b5e2d37a73b726f9
    public class TabPage: AbstractHtmlElementControl
    {
        private readonly Control head;
        private readonly CssName headItemCssName;
        private readonly CssName headLinkCssName;
        private readonly Control content;

        /// <summary>
        /// 标签页
        /// </summary>
        public TabPage()
            : this(DataResourceCreatingType.None)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected TabPage(DataResourceCreatingType dataResourceCreatingType)
            :base(HtmlTag.Div, dataResourceCreatingType)
        {
            Controls.Add(head = new Control());
            headItemCssName = new CssName();
            headLinkCssName = new CssName();
            Controls.Add(content = new Control());
        }

        /// <summary>
        /// 标签名
        /// </summary>
        [XmlIgnoreValue("")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        internal string PageIndex
        {
            get
            {
                return String.IsNullOrEmpty(Name)
                    ? (Parent == null
                        ? ClientId
                        : Parent.Controls.IndexOf(this).ToString())
                    : Name;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public TabPage SetName(string value)
        {
            Name = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlCollection Head
        {
            get { return head.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CssName HeadItemCssName
        {
            get { return headItemCssName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string ExecuteHeadItemCssName()
        {
            return HeadItemCssName.Execute(RunningContext, head);
        }

        /// <summary>
        /// 
        /// </summary>
        public CssName HeadLinkCssName
        {
            get { return headLinkCssName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string ExecuteHeadLinkCssName()
        {
            return HeadLinkCssName.Execute(RunningContext, head);
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlCollection Content
        {
            get { return content.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public TabPage AddHead(params Control[] controls)
        {
            head.Controls.Add(controls);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controls"></param>
        /// <returns></returns>
        public TabPage AddContent(params Control[] controls)
        {
            content.Controls.Add(controls);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderHead(HtmlWriter writer)
        {
            head.RenderControl(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderContent(HtmlWriter writer)
        {
            content.RenderControl(writer);
        }
    }
}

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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("add77403-3537-4a96-94fb-4d0af98ae9b1")] //0374d7ad3735964a94fb4d0af98ae9b1
    public sealed class HtmlDiv : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlDiv()
            : base( HtmlTag.Div )
        {
        }

        /// <summary>
        /// 特殊用途
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(HtmlDivSpecialPurpose.None)]
        public HtmlDivSpecialPurpose SpecialPurpose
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

            if (SpecialPurpose == HtmlDivSpecialPurpose.DragScroll)
            {
                Script.RegisterExternalJsResource("Ea.Web.Resources.Ea.UI.enableDragScroll.js");
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".enableDragScroll();"));
            }
        }
    }
}

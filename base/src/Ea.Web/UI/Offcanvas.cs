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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 侧拉层
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("6c7c8203-373f-49ce-816c-33a25c91dbe8")] //03827c6c3f37ce49816c33a25c91dbe8
    [XmlSerializable]
    public class Offcanvas: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public Offcanvas(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableBackdrop
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EnableScroll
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

            if (EnableScroll)
            {
                Attributes.Add("data-bs-scroll", "true");
            }

            if (!EnableBackdrop)
            {
                Attributes.Add("data-bs-backdrop", "false");
            }
        }
    }
}

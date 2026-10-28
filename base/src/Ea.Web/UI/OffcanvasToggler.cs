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
    /// 侧边栏触发器
    /// </summary>
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("6d7c8203-cec4-460f-a17d-4e4592125d54")] //03827c6dc4ce0f46a17d4e4592125d54
    [XmlSerializable]
    public sealed class OffcanvasToggler: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public OffcanvasToggler(): base(HtmlTag.A)
        {
        }


        /// <summary>
        /// 
        /// </summary>
        public string Target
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

            Attributes.Add("data-bs-toggle", "offcanvas");
            if (!String.IsNullOrEmpty(Target))
            {
                Attributes.Add("data-bs-target", Target);
            }
        }
    }
}

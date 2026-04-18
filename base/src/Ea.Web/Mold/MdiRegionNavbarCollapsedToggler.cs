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
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Web.Nav;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 在Mdi区展开或收缩导航菜单（一般位于左边）
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("95369503-01bc-400f-ae03-37c8f0d6df98")] //03953695bc010f40ae0337c8f0d6df98
    public sealed class MdiRegionNavbarCollapsedToggler : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiRegionNavbarCollapsedToggler()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);

            MdiControllerOptions mdiControllerOptions = DataContext.Get<MdiControllerOptions>();
            MenuRegionInstance mri = DataContext.Get<MenuRegionInstance>();

            Attributes.Add(HtmlAttribute.Onclick, new JavascriptBuilder()
                .Append(mdiControllerOptions.Center).Append(".getRegion(")
                .String(mri.Item.Id.ToString())
                .Append(").toggleNavbarCollapsed();")
                .ToString());
        }
    }
}

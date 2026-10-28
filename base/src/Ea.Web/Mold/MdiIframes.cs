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
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("0ad77403-7158-4a65-8e8a-a212143b1eba")] //0374d70a5871654a8e8aa212143b1eba
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Scaffolding)]
    public sealed class MdiIframes: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiIframes(): base(HtmlTag.Div)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MdiControllerOptions centerOptions = DataContext.Get<MdiControllerOptions>();
            MenuRegionInstance mri = DataContext.Get<MenuRegionInstance>();

            JavascriptBuilder jsBuilder = new JavascriptBuilder("new Ea.Mdi.Iframes(")
                // center
                .Append(centerOptions.Center)
                // container
                .CommaString(ClientId)
                // options
                .Comma(new JsonObject().AddValue("region", mri.Item.Id.ToString()))
                .Append(");");
            Script.RegisterAfterJs(jsBuilder.ToString());
        }
    }
}

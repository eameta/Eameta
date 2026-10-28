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
using Ea.Web.Responsive;
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Json;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(IsShowClientId)})]
    [GuidAttribute("086c8303-2e5f-403b-9b54-79b37b8bbcf3")] //03836c085f2e3b409b5479b37b8bbcf3
    [ControlTag(ControlTag.Scaffolding)]
    public sealed class MdiRegion: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiRegion()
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
            string region = mri.Item.Id.ToString();

            ResponderKey currentHomeResponderKey = ((IMenuRegion)mri.Item).StartResponderKey;
            if (currentHomeResponderKey.IsEmpty)
            {
                currentHomeResponderKey = Responder.Get<MdiHomeDefault>(RunningContext).Key;
            }
            string homeUrl = UrlBuilder.Create(RunningContext, currentHomeResponderKey).ToAbsoluteUrl(RunningContext, Request);

            JsonObject regionOptions = new JsonObject()
                .AddValue("id", region.ToString())
                .AddValue("homeUrl", homeUrl);

            Script.RegisterAfterJs(new JavascriptBuilder("new Ea.Mdi.Region(")
                .Append(options.Center)
                .CommaString(ClientId)
                .Comma(regionOptions).Append(");"));
        }
    }
}

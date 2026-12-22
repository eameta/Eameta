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
using Ea.Web.Responsive;
using Ea.Authorization;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 在Mdi区打开指定页面
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("d9807f03-b654-4032-a92d-9e9b0c07e5f2")] //037f80d954b63240a92d9e9b0c07e5f2
    public sealed class MdiHyperlink : AbstractHtmlContainerElementControl, IResponderKeyControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 页面地址
        /// </summary>
        public ResponderKey ResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(MdiOpenMethod.ActiveNew)]
        public MdiOpenMethod MdiOpenMethod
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

            IsShowClientId = true;
            AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);

            if (ResponderKey.IsEmpty)
            {
                SetVisible(false);
                return;
            }

            Responder responder = Responder.Get(RunningContext, ResponderKey);
            if (!responder.CheckInternal(RunningContext, Principal.Current, true))
            {
                SetVisible(false);
                return;
            }

            MdiControllerOptions mdiControllerOptions = DataContext.Get<MdiControllerOptions>();

            JsonObject options = new JsonObject()
                .AddValue("region", Comb.Empty.ToString())
                .AddValue("method", MdiOpenMethod.ToString());

            Attributes.Add(HtmlAttribute.Onclick, new JavascriptBuilder()
                .Append(mdiControllerOptions.Center).Append(".open(")
                .String(UrlBuilder.Create(RunningContext, ResponderKey).ToAbsoluteUrl(RunningContext, Request))
                .Comma(options)
                .Append(");")
                .ToString());
        }
    }
}

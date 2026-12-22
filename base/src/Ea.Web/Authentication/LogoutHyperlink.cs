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

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Other)]
    [XmlSerializable]
    [GuidAttribute("eed67403-9d44-49ec-a63c-d06056a5af13")] //0374d6ee449dec49a63cd06056a5af13
    public sealed class LogoutHyperlink : AbstractHtmlContainerElementControl, IResponderKeyControl
    {
        /// <summary>
        /// 
        /// </summary>
        public LogoutHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 确认文字
        /// </summary>
        public AbstractText ConfirmMessage
        {
            get;
            set;
        }

        /// <summary>
        /// 注销后动作
        /// </summary>
        public LogoutFollowupAction FollowupAction
        {
            get;
            set;
        }

        /// <summary>
        /// 转向页面地址
        /// </summary>
        public ResponderKey ResponderKey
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

            JsonObject options = new JsonObject()
                .AddValue("followupAction", FollowupAction.ToString());
            if (!ResponderKey.IsEmpty)
            {
                options.AddValue("jumpUrl", UrlBuilder.Create(RunningContext, ResponderKey).ToAbsoluteUrl(RunningContext, Request));
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this)
                                              .Append(".logout(")
                                              .String(ConfirmMessage?.Get(RunningContext))
                                              .Comma(options)
                                              .Append(");"));
        }
    }
}

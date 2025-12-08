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
    public sealed class LogoutHyperlink : AbstractHtmlContainerElementControl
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

            JsonDictionary options = new JsonDictionary()
                .Add("followupAction", FollowupAction.ToString());
            if (!ResponderKey.IsEmpty)
            {
                options.Add("jumpUrl", UrlBuilder.Create(RunningContext, ResponderKey).ToAbsoluteUrl(RunningContext, Request));
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this)
                                              .Append(".logout(")
                                              .String(ConfirmMessage?.Get(RunningContext))
                                              .Comma(options)
                                              .Append(");"));
        }
    }
}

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

using Ea.Data;
using Ea.Xml;
using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ea.Net;
using Ea.Json;

namespace Ea.Web.UI
{
    /// <summary>
    /// 提交式链接，用于参数比较长的情况
    /// </summary>
    public class PostHyperlink: AbstractHtmlContainerElementControl
    {
        private ResponderKey responderKey;
        private Type unevaluatedResponderType;
        private NameObjectCollection parameters;
        private NameObjectCollection forms;

        /// <summary>
        /// 
        /// </summary>
        public PostHyperlink()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected PostHyperlink(DataResourceCreatingType dataResourceCreatingType) : base(HtmlTag.A, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 响应者标识（优先采用）
        /// </summary>
        public virtual ResponderKey ResponderKey
        {
            get { return responderKey; }
            set { SetResponderKeyInternal(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PostHyperlink SetResponderKey(ResponderKey value)
        {
            return SetResponderKeyInternal(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public PostHyperlink SetResponder<T>()
        {
            if (HasRunningContext())
            {
                return SetResponderKeyInternal(Responder.Get<T>(RunningContext).Key);
            }
            unevaluatedResponderType = typeof(T);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderType"></param>
        /// <returns></returns>
        public PostHyperlink SetResponder(Type responderType)
        {
            ArgumentValidation.CheckNull(nameof(responderType), responderType);
            if (HasRunningContext())
            {
                return SetResponderKeyInternal(Responder.Get(RunningContext, responderType).Key);
            }
            unevaluatedResponderType = responderType;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected PostHyperlink SetResponderKeyInternal(ResponderKey value)
        {
            if (LifePeriod >= ControlLifePeriod.PreRender)
            {
                throw new CodeException(String.Format("Set {0} responder too late, Please invoke SetResponderKey before PreRender.", GetType()));
            }
            responderKey = value;
            return this;
        }

        /// <summary>
        /// 链接参数集合
        /// </summary>
        public NameObjectCollection Parameters
        {
            get { return parameters ??= new NameObjectCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public PostHyperlink AddParameter(string name, object value)
        {
            Parameters.Add(name, value);
            return this;
        }

        /// <summary>
        /// 提交参数集合
        /// </summary>
        public NameObjectCollection Forms
        {
            get { return forms ??= new NameObjectCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public PostHyperlink AddForm(string name, object value)
        {
            Forms.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public PostHyperlink AddForms(string name, object value)
        {
            Forms.Add(name, value);
            return this;
        }

        /// <summary>
        /// 直接地址，仅当响应者标识为空时生效
        /// </summary>
        [XmlIgnore]
        public virtual string Href
        {
            get;
            set;
        }

        /// <summary>
        /// 启用历史路径栈功能
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableHistory
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PostHyperlink SetEnableHistory(bool value)
        {
            EnableHistory = value;
            return this;
        }

        /// <summary>
        /// 呈现前方法，在此设置链接控件的属性，之后进行统一处理
        /// </summary>
        protected virtual void PreRendering()
        {
            if (unevaluatedResponderType != null && ResponderKey.IsEmpty)
            {
                ResponderKey = Responder.Get(RunningContext, unevaluatedResponderType).Key;
            }

            if (!ResponderKey.IsEmpty)
            {
                Responder responder = Responder.Get(RunningContext, ResponderKey);
                if (!responder.Check(RunningContext, true))
                {
                    Visible = false;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override sealed void PreRender()
        {
            base.PreRender();

            PreRendering();
            if (!Visible)
            {
                return;
            }

            UrlBuilder urlBuilder = null;
            if (!ResponderKey.IsEmpty)
            {
                // 区分单模版和多模版，尽量减少涉及的元模型，确保在系统异常时，链接也能正常执行。
                if (ResponderKey.IsSingle)
                {
                    ResponderMold mold = ResponderMold.GetManager(Kernel).Get(ResponderKey.MoldId);
                    if (mold.Check(RunningContext, true))
                    {
                        urlBuilder = new UrlBuilder(mold);
                        urlBuilder.BatchAdd(Parameters);
                    }
                }
                else
                {
                    Responder responder = Responder.Get(RunningContext, ResponderKey);
                    if (responder.Check(RunningContext, true))
                    {
                        urlBuilder = new UrlBuilder(responder);
                        urlBuilder.BatchAdd(Parameters);
                    }
                }
            }

            string url = null;
            if (urlBuilder != null)
            {
                url = urlBuilder.ToAbsoluteUrl(RunningContext, Request);
            }
            else
            {
                if (!string.IsNullOrEmpty(Href))
                {
                    url = new SimpleUrlBuilder(Request.ResolveUrl(Href)).BatchAdd(Parameters).ToUrl(RunningContext);
                }
            }

            JsonObject formsJson = new JsonObject();
            foreach(string name in Forms.Keys)
            {
                object value = Forms[name];
                formsJson.AddValue(name, Kernel.Plain.Serialize(value));
            }
            // 加上csrf
            formsJson.AddValue(HtmlForm.CSRF_INPUT_NAME, CsrfToken.Create(RunningContext));

            JavascriptBuilder jsBuilder = new JavascriptBuilder().Append("javascript:");
            if (EnableHistory)
            {
                jsBuilder.Append("Ea.Pages.add();");
            }
            string js = jsBuilder.Append("Ea.Pages.post(")
                .String(url).Comma(formsJson)
                .Append(");").ToString();
            Attributes.Add(HtmlAttribute.Href, js);
        }
    }
}

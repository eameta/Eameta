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

using Ea.Authentication;
using Ea.Data;
using Ea.Globalization;
using Ea.Json;
using Ea.Web.Data.Operational;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Application)]
    [XmlSerializable]
    [Children]
    [Script(AfterImports = new string[] { "Ea.Web.Authentication.Login.js" })]
    [GuidAttribute("b8d37403-19ef-427b-bddf-9645d7cf6db3")] //0374d3b8ef197b42bddf9645d7cf6db3
    public sealed class LoginBox : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public LoginBox(): base(HtmlTag.Form, DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(LoginSuccessActionType.Redirect)]
        [PropertyDesigner(InstantSaving = true)]
        public LoginSuccessActionType SuccessActionType
        {
            get;
            set;
        } = LoginSuccessActionType.Redirect;

        /// <summary>
        /// 成功跳转页面
        /// </summary>
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicRedirect))]
        public ResponderKey SuccessResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 成功回到前页面
        /// </summary>
        [XmlIgnoreValue(false)]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicRedirect))]
        public bool SuccessUseReferrer
        {
            get;
            set;
        }

        /// <summary>
        /// 成功刷新父页面
        /// </summary>
        [XmlIgnoreValue(false)]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicCloseDialog))]
        public bool SuccessRefreshParent
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        [XmlElement(true)]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicCustom))]
        public string SuccessCustomJs
        {
            get;
            set;
        }

        /// <summary>
        /// 成功后延迟跳转时间，单位毫秒
        /// </summary>
        [XmlIgnoreValue(0)]
        public int SuccessDelay
        {
            get;
            set;
        }

        /// <summary>
        /// 显示成功提示信息
        /// </summary>
        [XmlIgnoreValue(false)]
        [PropertyDesigner(InstantSaving = true)]
        public bool SuccessToast
        {
            get;
            set;
        }

        /// <summary>
        /// 成功提示信息文本
        /// </summary>
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicShowToast))]
        public AbstractText SuccessToastText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new LoginOptions(ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<LoginOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            LoginOptions ajaxLoginOptions = DataContext.Get<LoginOptions>();

            JsonObject schema = new JsonObject();
            foreach(Type credentialType in Kernel.Extension.SimpleClass(typeof(ICredential)).Types)
            {
                if (credentialType == typeof(IdentityCredential))
                {
                    continue;
                }

                XmlClass xmlClass = XmlClass.GetPool(Kernel).Get(credentialType);
                schema.Add(Plain.Serialize(xmlClass.Id), null);
            }

            JsonObject options = new JsonObject()
                .AddValue(nameof(SuccessActionType), SuccessActionType.ToString())
                .AddValue(nameof(SuccessToast), SuccessToast);
            if (SuccessToast)
            {
                options.AddValue(nameof(SuccessToastText), SuccessToastText?.Get(RunningContext) ?? "登录成功");
            }

            switch (SuccessActionType)
            {
                // 跳转
                case LoginSuccessActionType.Redirect:
                    if (SuccessUseReferrer)
                    {
                        options.AddValue(nameof(SuccessUseReferrer), SuccessUseReferrer);
                    }
                    else if (!SuccessResponderKey.IsEmpty)
                    {
                        options.AddValue(nameof(SuccessResponderKey), UrlBuilder.Create(RunningContext, SuccessResponderKey).ToAbsoluteUrl(RunningContext, Request));
                    }
                    break;

                // 刷新
                case LoginSuccessActionType.Refresh:
                    break;

                // 关闭弹框
                case LoginSuccessActionType.CloseDialog:
                    options.AddValue(nameof(SuccessRefreshParent), SuccessRefreshParent);
                    break;

                // 自定义
                case LoginSuccessActionType.Custom:
                    if (!string.IsNullOrEmpty(SuccessCustomJs))
                    {
                        options.Add(nameof(SuccessCustomJs), new JsonValue(SuccessCustomJs, true));
                    }
                    break;
            }
            
            ajaxLoginOptions.Javascript.Clear().Append("let ").Append(ClientId).Append("=").Append("new Ea.Login(").Append(schema).Comma(options).Append(");");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            if (!IsDesigningControl)
            {
                LoginOptions options = DataContext.Get<LoginOptions>();
                Script.RegisterAfterJs(options.Javascript, true);
            }
        }

        #region 属性动态忽略判断器

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicRedirect : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                LoginBox box = (LoginBox)instance;
                return box.SuccessActionType != LoginSuccessActionType.Redirect;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicCloseDialog : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                LoginBox box = (LoginBox)instance;
                return box.SuccessActionType != LoginSuccessActionType.CloseDialog;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicCustom : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                LoginBox box = (LoginBox)instance;
                return box.SuccessActionType != LoginSuccessActionType.Custom;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicShowToast : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                LoginBox box = (LoginBox)instance;
                return !box.SuccessToast;
            }
        }

        #endregion

    }
}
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
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.PlainSerialization;
using Ea.Web.Properties;

namespace Ea.Web.UI
{
    /// <summary>
    /// 模态对话窗口控制参数
    /// </summary>
    public sealed class ModalOptions
    {
        private string invoker;

        /// <summary>
        /// 
        /// </summary>
        public string Invoker
        {
            get { return invoker; }
            set { invoker = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ModalOptions SetInvoker(string value)
        {
            Invoker = value;
            return this;
        }

        /// <summary>
        /// 窗口返回对应的处理动作。
        /// 按钮返回（即“回退到尽头再回退”）时执行；此外，只要窗口中的页面发生过任何请求
        /// （回发、刷新、跳转等），关闭窗口（X 按钮、ESC、页面主动调用 closeModal）也等同于
        /// “回退到尽头再回退”，执行该动作。配置为 <see cref="ModalReturnAction.None"/> 时不执行任何动作。
        /// </summary>
        public ModalReturnAction ReturnAction
        {
            get;
            set;
        }

        /// <summary>
        /// 设置窗口返回对应的处理动作（按钮返回、回退到尽头再回退、以及页面发生过请求后关闭窗口时执行）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ModalOptions SetOkAction(ModalReturnAction value)
        {
            ReturnAction = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonObject ToJson()
        {
            JsonObject json = new JsonObject();
            if (ReturnAction != ModalReturnAction.None)
            {
                json.AddValue("onReturn", ReturnAction.ToString());
            }
            return json;
        }

        /// <summary>
        /// 根据模态窗口参数处理按钮动作
        /// </summary>
        /// <param name="button"></param>
        /// <param name="followupAction"></param>
        internal static void InternalProcess(HtmlButton button, ButtonFollowupAction followupAction)
        {
            switch (followupAction)
            {
                case ButtonFollowupAction.Return:
                    button.HttpContext.WriteJson4CloseModal(followupAction);
                    return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Plain.Serialize(new string[]
                                              {
                                                  Invoker,
                                                  ReturnAction.ToString()
                                              });
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<ModalOptions>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, ModalOptions value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override ModalOptions Deserialize(Kernel kernel, string text)
            {
                string[] arguments = CsvUtil.Split(text);
                if (arguments.Length != 2)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Web_UI_ModalOptions_InvalidFormat, text));
                }
                try
                {
                    ModalOptions options = new ModalOptions();
                    options.Invoker = arguments[0];
                    options.ReturnAction = Plain.DeserializeEnum<ModalReturnAction>(arguments[1]);
                    return options;
                }
                catch (Exception ex)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Web_UI_ModalOptions_InvalidFormat, text), ex);
                }
            }
        }

        #endregion
    }
}

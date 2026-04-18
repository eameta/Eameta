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
using Ea.Authentication;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Application)]
    [XmlSerializable(IgnoreProperties = new string[] { "IsShowClientId" })]
    [GuidAttribute("b9d37403-ceee-4435-8f8f-61fc41a05857")] //0374d3b9eece35448f8f61fc41a05857
    public sealed class AjaxLoginPasswordInput : AbstractHtmlInputValue<string>
    {
        /// <summary>
        /// 
        /// </summary>
        public AjaxLoginPasswordInput(): base(HtmlInputType.Password)
        {
        }

        /// <summary>
        /// 回车键登录
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool LoginOnEnter
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected override bool EnableFocusOut
        {
            get => !LoginOnEnter;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            JsonDictionary options = new JsonDictionary();
            if (LoginOnEnter)
            {
                options.Add(nameof(LoginOnEnter), LoginOnEnter);
            }

            IsShowClientId = true;
            ajaxLoginOptions.Javascript.Append(ajaxLoginOptions.Manager)
                .Append(".addInput(")
                .Append("new Ea.AjaxLogin.PasswordInput(")
                    .String(ClientId)
                    .CommaString(Plain.Serialize(Kernel.GetTypeId<LoginNamePasswordCredential>()))
                    .Comma(options)
                .Append(")")
                .Append(");");
        }
    }
}

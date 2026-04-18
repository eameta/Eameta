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
    [XmlSerializable(IgnoreProperties = new string[]{"IsShowClientId"})]
    [GuidAttribute("b9d37403-3f35-433c-8d6f-63f2dcdcac8e")] //0374d3b9353f3c438d6f63f2dcdcac8e
    public sealed class AjaxLoginNameInput : AbstractHtmlInputValue<string>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            IsShowClientId = true;
            ajaxLoginOptions.Javascript.Append(ajaxLoginOptions.Manager)
                .Append(".addInput(")
                .Append("new Ea.AjaxLogin.LoginNameInput(")
                    .String(ClientId)
                    .CommaString(Plain.Serialize(Kernel.GetTypeId<LoginNamePasswordCredential>()))
                    .Comma(new JsonDictionary().Add("errorMsgEmpty", "登录名不能为空！"))
                .Append(")")
                .Append(");");
        }
    }
}

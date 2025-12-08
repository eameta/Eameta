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

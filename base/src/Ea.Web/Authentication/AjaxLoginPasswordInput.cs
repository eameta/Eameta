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

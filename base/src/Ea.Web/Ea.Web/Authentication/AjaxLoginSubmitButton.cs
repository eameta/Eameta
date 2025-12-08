using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Application)]
    [XmlSerializable(IgnoreProperties = new string[] { nameof(IsShowClientId) })]
    [HtmlTag(HtmlTag.Button)]
    [GuidAttribute("bad37403-5e48-452c-9339-148222fd49bc")] //0374d3ba485e2c459339148222fd49bc
    public sealed class AjaxLoginSubmitButton : AbstractHtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        public AjaxLoginSubmitButton()
        {
            Attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AjaxLoginOptions ajaxLoginOptions = DataContext.Get<AjaxLoginOptions>();

            IsShowClientId = true;
            ajaxLoginOptions.Javascript.Append(ajaxLoginOptions.Manager)
                                                    .Append(".addButton(").String(ClientId).Append(");");
        }
    }
}

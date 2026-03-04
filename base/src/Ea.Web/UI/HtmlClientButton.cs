using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("bcc76e03-47c0-4812-861d-f128347a187a")] //036ec7bcc0471248861df128347a187a
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public class HtmlClientButton: AbstractHtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
        }
    }
}

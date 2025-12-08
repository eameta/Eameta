using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 关闭按钮
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("807c8203-c82c-4a18-ab9f-05be021b4f09")] //03827c802cc8184aab9f05be021b4f09
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public sealed class CloseButton: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public CloseButton(): base(HtmlTag.Button)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataBsDismiss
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

            if (!string.IsNullOrEmpty(DataBsDismiss))
            {
                Attributes.Add(HtmlAttribute.DataDismiss, DataBsDismiss);
            }
        }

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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 侧拉层
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("6c7c8203-373f-49ce-816c-33a25c91dbe8")] //03827c6c3f37ce49816c33a25c91dbe8
    [XmlSerializable]
    public class Offcanvas: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public Offcanvas(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableBackdrop
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EnableScroll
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

            if (EnableScroll)
            {
                Attributes.Add("data-bs-scroll", "true");
            }

            if (!EnableBackdrop)
            {
                Attributes.Add("data-bs-backdrop", "false");
            }
        }
    }
}

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 侧边栏触发器
    /// </summary>
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("6d7c8203-cec4-460f-a17d-4e4592125d54")] //03827c6dc4ce0f46a17d4e4592125d54
    [XmlSerializable]
    public sealed class OffcanvasToggler: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public OffcanvasToggler(): base(HtmlTag.A)
        {
        }


        /// <summary>
        /// 
        /// </summary>
        public string Target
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

            Attributes.Add("data-bs-toggle", "offcanvas");
            if (!String.IsNullOrEmpty(Target))
            {
                Attributes.Add("data-bs-target", Target);
            }
        }
    }
}

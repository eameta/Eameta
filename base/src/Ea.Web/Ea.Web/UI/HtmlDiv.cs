using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("add77403-3537-4a96-94fb-4d0af98ae9b1")] //0374d7ad3735964a94fb4d0af98ae9b1
    public sealed class HtmlDiv : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlDiv()
            : base( HtmlTag.Div )
        {
        }

        /// <summary>
        /// ∆Ù”√Masonry≤ºæ÷ https://github.com/desandro/masonry
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool EnableMasonry
        {
            get; set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (EnableMasonry)
            {
                AddAttribute("data-masonry", "{\"percentPosition\":true}");
                if (!CssName.Contains(LayoutCssName.Row))
                {
                    CssName.Add(LayoutCssName.Row);
                }
            }
        }
    }
}

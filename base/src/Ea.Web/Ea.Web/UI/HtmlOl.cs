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
    [Children(typeof(HtmlLi), false, Repeatable = true)]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Ol)]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("b2d77403-da51-4774-a038-0ffd4284aa15")] //0374d7b251da7447a0380ffd4284aa15
    public sealed class HtmlOl : AbstractHtmlLiContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlOl()
            : base(HtmlTag.Ol)
        {
        }
    }
}

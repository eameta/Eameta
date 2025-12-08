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
    [HtmlTag(HtmlTag.Ul)]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("b3d77403-1dbc-4929-898e-bc3c08f5c1a1")] //0374d7b3bc1d2949898ebc3c08f5c1a1
    public sealed class HtmlUl : AbstractHtmlLiContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlUl()
            : base(HtmlTag.Ul)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isRepeatable"></param>
        public HtmlUl(bool isRepeatable)
            : base(HtmlTag.Ul)
        {
            IsRepeatable = isRepeatable;
        }
    }
}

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
    public abstract class AbstractHtmlDlChild : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        protected AbstractHtmlDlChild(HtmlTag tag) : base(tag)
        {
        }
    }
}

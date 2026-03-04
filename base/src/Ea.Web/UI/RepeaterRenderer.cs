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
    public abstract class RepeaterRenderer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="repeater"></param>
        /// <param name="writer"></param>
        internal void InternalRender(Repeater repeater, HtmlWriter writer)
        {
            Render(repeater, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repeater"></param>
        /// <param name="writer"></param>
        protected abstract void Render(Repeater repeater, HtmlWriter writer);
    }
}

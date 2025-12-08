using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HtmlInputBoolean: AbstractHtmlInputValue<Boolean>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputBoolean(): base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public HtmlInputBoolean(HtmlInputType type)
            : base(type)
        {
        }
    }
}

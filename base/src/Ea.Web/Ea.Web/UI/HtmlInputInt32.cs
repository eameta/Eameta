using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("b1d77403-c940-4d74-a0fe-5147104ca62b")] //0374d7b140c9744da0fe5147104ca62b
    public sealed class HtmlInputInt32: AbstractHtmlInputValue<Int32>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputInt32(): base(HtmlInputType.Number)
        {
        }
    }
}

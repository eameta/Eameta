using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("7ae86e03-4ebd-43fc-8849-1364cbe6ad0c")] //036ee87abd4efc4388491364cbe6ad0c
    public sealed class HtmlInputInt64: AbstractHtmlInputValue<Int64>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputInt64(): base(HtmlInputType.Number)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("963b8103-0d2a-46ac-8c76-2ba3b9498541")] //03813b962a0dac468c762ba3b9498541
    public sealed class HtmlInputDecimal: AbstractHtmlInputValue<Decimal>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputDecimal(): base(HtmlInputType.Text)
        {
        }
    }
}

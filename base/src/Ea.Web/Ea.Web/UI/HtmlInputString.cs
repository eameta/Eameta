using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("b1d77403-a570-4f80-825f-fe0f22c05fd7")] //0374d7b170a5804f825ffe0f22c05fd7
    public sealed class HtmlInputString: AbstractHtmlInputValue<string>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputString(): base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public HtmlInputString(HtmlInputType type)
            : base(type)
        {
        }
    }
}

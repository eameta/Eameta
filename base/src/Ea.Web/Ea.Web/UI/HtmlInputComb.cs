using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("0ed77403-2668-4f5f-b965-397ce94d5373")] //0374d70e68265f4fb965397ce94d5373
    public sealed class HtmlInputComb: AbstractHtmlInputValue<Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlInputComb(): base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="initialValue"></param>
        public HtmlInputComb(HtmlInputType type, Comb initialValue)
            : base(type)
        {
            InitialValue = initialValue;
        }
    }
}

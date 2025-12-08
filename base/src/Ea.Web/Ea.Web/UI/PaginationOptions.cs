using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(PaginationOptions))]
    [GuidAttribute("bbd77403-cc9d-4fd5-923b-29ca1a02860d")] //0374d7bb9dccd54f923b29ca1a02860d
    public sealed class PaginationOptions
    {
        /// <summary>
        /// 
        /// </summary>
        public string VariableName
        {
            get;
            set;
        }
    }
}

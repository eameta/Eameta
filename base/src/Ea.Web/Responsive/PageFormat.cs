using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PageFormat: AbstractPageFormat
    {
        private static readonly IPageFormat instance = new PageFormat();

        /// <summary>
        /// 
        /// </summary>
        internal static IPageFormat Instance
        {
            get { return instance; }
        }
    }
}

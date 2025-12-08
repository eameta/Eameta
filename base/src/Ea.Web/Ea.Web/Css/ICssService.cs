using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public interface ICssService
    {
        /// <summary>
        /// 
        /// </summary>
        EnumCssNameManager EnumCssNames { get; }

        /// <summary>
        /// 
        /// </summary>
        GlobalCss GlobalCss { get; }
    }
}

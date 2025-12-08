using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public interface IScriptService
    {
        /// <summary>
        /// 
        /// </summary>
        GlobalScript GlobalScript { get; }

        /// <summary>
        /// 
        /// </summary>
        string MinimumJavascript
        {
            get;
        }
    }
}

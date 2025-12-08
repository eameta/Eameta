using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 可在网页上显示的图标基类
    /// </summary>
    public abstract class Icon
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract IconKey Key
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract string GetHtml();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public abstract string GetDisplayName(IRunningContext runningContext);
    }
}

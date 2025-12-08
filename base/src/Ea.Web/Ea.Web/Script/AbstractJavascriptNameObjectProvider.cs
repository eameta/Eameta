using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJavascriptNameObjectProvider : IJavascriptNamedObjectProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract string[] Names { get; }

        /// <summary>
        /// 
        /// </summary>
        public virtual Type[] ServiceTypes
        {
            get { return CUtil.EmptyTypes; }
        }
    }
}

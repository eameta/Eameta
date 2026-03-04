using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 图标键
    /// </summary>
    public abstract class IconKey
    {
        /// <summary>
        /// 
        /// </summary>
        public const char SPLITTER = '@';

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        protected IconKey(string group)
        {
            Group = group;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Group
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract string WithoutGroup();
    }
}

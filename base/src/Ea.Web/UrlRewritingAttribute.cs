using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class UrlRewritingAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="regex"></param>
        /// <param name="replace"></param>
        /// <param name="pattern"></param>
        public UrlRewritingAttribute(string regex, string replace, string pattern)
        {
            Regex = regex;
            Replace = replace;
            Pattern = pattern;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Regex
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Replace
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Pattern
        {
            get;
        }
    }
}

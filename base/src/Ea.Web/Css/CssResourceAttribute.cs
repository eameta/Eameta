using System;
using Ea.Web.Resource;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
    public class CssResourceAttribute : WebResourceAttribute
    {
        private const string CONTENT_TYPE = "text/css";

        private readonly CssType type;
        private readonly string[] requires;
        private string[] children;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        public CssResourceAttribute(string resourceName)
            : this(resourceName, CssType.Private, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="type"></param>
        /// <param name="requires"></param>
        public CssResourceAttribute(string resourceName, CssType type, string[] requires)
            : base(resourceName, CONTENT_TYPE, typeof(CssResourceReader), false)
        {
            this.type = type;
            this.requires = requires;
        }

        /// <summary>
        /// 
        /// </summary>
        public CssType Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] Requires
        {
            get { return requires; }
        }

        /// <summary>
        /// 子样式
        /// </summary>
        public string[] Children
        {
            get { return children; }
            set { children = value; }
        }
    }
}
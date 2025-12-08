using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class HtmlTagAttribute: Attribute
    {
        private readonly HtmlTag tagKey;
        private readonly string tagName;
        private readonly string type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        public HtmlTagAttribute(HtmlTag tagKey)
        {
            this.tagKey = tagKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        /// <param name="type"></param>
        public HtmlTagAttribute(HtmlTag tagKey, string type)
        {
            this.tagKey = tagKey;
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        public HtmlTagAttribute(string tagName)
        {
            this.tagName = tagName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="type"></param>
        public HtmlTagAttribute(string tagName, string type)
        {
            this.tagName = tagName;
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlTag TagKey
        {
            get { return tagKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TagName
        {
            get { return tagName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Type
        {
            get { return type; }
        }
    }
}

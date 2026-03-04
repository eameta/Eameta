using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
    public sealed class EnumCssTargetAttribute: Attribute
    {
        private readonly HtmlTag tagKey;
        private readonly string tagName;
        private readonly string type;
        private readonly Type controlType;

        /// <summary>
        /// 
        /// </summary>
        public EnumCssTargetAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        public EnumCssTargetAttribute(HtmlTag tagKey)
        {
            this.tagKey = tagKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        /// <param name="type"></param>
        public EnumCssTargetAttribute(HtmlTag tagKey, string type)
        {
            this.tagKey = tagKey;
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        public EnumCssTargetAttribute(string tagName)
        {
            this.tagName = tagName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="type"></param>
        public EnumCssTargetAttribute(string tagName, string type)
        {
            this.tagName = tagName;
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlType"></param>
        public EnumCssTargetAttribute(Type controlType)
        {
            this.controlType = controlType;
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

        /// <summary>
        /// 控件类型
        /// </summary>
        public Type ControlType
        {
            get { return controlType; }
        }
    }
}

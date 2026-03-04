using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public class EnumCssNameAttribute: Attribute
    {
        private readonly EnumCssType cssType;
        private readonly string guidString;
        private readonly string cssName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssType"></param>
        /// <param name="arg"></param>
        public EnumCssNameAttribute(EnumCssType cssType, string arg)
        {
            this.cssType = cssType;
            switch(cssType)
            {
                case EnumCssType.Meta:
                    guidString = arg;
                    break;

                case EnumCssType.Inbuilt:
                    cssName = arg;
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public EnumCssType CssType
        {
            get { return cssType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string CombString
        {
            get { return guidString; }
        }

        /// <summary>
        /// 固定名字
        /// </summary>
        public string FixedName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CssName
        {
            get { return cssName; }
        }
    }
}

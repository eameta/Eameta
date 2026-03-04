using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum)]
    public sealed class EnumCssGroupAttribute : Attribute
    {
        /// <summary>
        /// 仅供代码调用，不用于配置选择及自定义（比如：设计类界面）
        /// </summary>
        public bool CodeOnly
        {
            get;
            set;
        }
    }
}

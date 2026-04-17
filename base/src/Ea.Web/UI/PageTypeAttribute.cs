using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面类型特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class PageTypeAttribute: Attribute
    {
        /// <summary>
        /// 页面类型特征
        /// </summary>
        /// <param name="defaultType"></param>
        /// <param name="formType"></param>
        public PageTypeAttribute(PageType defaultType, FormType formType)
        {
            DefaultType = defaultType;
            FormType = formType;
        }

        /// <summary>
        /// 默认页面类型
        /// </summary>
        public PageType DefaultType
        {
            get;
        }

        /// <summary>
        /// 表单类型
        /// </summary>
        public FormType FormType
        {
            get;
        }

        /// <summary>
        /// 是否禁用CSS
        /// </summary>
        public bool DisableCss
        {
            get;
            set;
        }

        /// <summary>
        /// 是否禁用JS
        /// </summary>
        public bool DisableJs
        {
            get;
            set;
        }

        /// <summary>
        /// 是否禁用设计入口
        /// </summary>
        public bool DisableDesignEntry
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public PageStyle PageStyle
        {
            get;
            set;
        } = PageStyle.Fluid;

        /// <summary>
        /// 
        /// </summary>
        public NullableBoolean EnableDataIsland
        {
            get;
            set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 属性设计器特征描述，用于为属性特殊指定设计器（通过Key来实现）
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class PropertyDesignerAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        public Type DeclaringType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DataType2
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data1
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data2
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data3
        {
            get;
            set;
        }

        /// <summary>
        /// 立即保存，比如有其它属性需要保存后开启或关闭
        /// </summary>
        public bool InstantSaving
        {
            get;
            set;
        }

        /// <summary>
        /// 动态判断是否忽略的接口实现类，实现接口<see cref="IControlPropertyIgnoreDynamicPredict"/>。
        /// </summary>
        public Type IgnoreDynamicPredict
        {
            get;
            set;
        }

        /// <summary>
        /// 占位文字
        /// </summary>
        public string PlaceHolder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int[] Int32Usuals
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Int32LowerLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Int32UpperLimit
        {
            get;
            set;
        }
    }
}

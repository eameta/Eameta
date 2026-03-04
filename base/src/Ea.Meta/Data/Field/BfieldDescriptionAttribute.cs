using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 字段描述特征基类
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public abstract class BfieldDescriptionAttribute: Attribute
    {
        /// <summary>
        /// 是否允许为空
        /// </summary>
        public bool IsEmptiable
        {
            get;
            set;
        }
    }
}

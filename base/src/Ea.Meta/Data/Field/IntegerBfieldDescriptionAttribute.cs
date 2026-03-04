using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 整数字段描述特征基类
    /// </summary>
    public abstract class IntegerBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public IntegerFormat UsualFormat
        {
            get;
            set;
        }
    }
}

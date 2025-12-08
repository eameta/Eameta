using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 长整数字段描述特征基类
    /// </summary>
    public sealed class Int64BfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {

        /// <summary>
        /// 
        /// </summary>
        public Int64BfieldMode Mode
        {
            get;
            set;
        }
    }
}

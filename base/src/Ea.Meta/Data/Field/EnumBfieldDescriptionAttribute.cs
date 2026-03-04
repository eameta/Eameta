using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 枚举字段描述特征基类
    /// </summary>
    public sealed class EnumBfieldDescriptionAttribute: FieldBfieldDescriptionAttribute
    {
        private readonly Type type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public EnumBfieldDescriptionAttribute(Type type)
        {
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }
    }
}

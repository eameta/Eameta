using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 带类型的枚举值（封装之后方便序列化和反序列化）
    /// </summary>
    public sealed class TypedEnum
    {
        private readonly object value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public TypedEnum(object value)
        {
            ArgumentValidation.CheckNull("value", value);
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            TypedEnum typedEnum = obj as TypedEnum;
            return typedEnum != null && Equals(Value, typedEnum.Value);
        }
    }
}

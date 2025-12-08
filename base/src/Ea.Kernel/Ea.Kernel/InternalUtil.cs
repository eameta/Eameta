using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    internal static class InternalUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string Serialize( Type type )
        {
            ArgumentValidation.CheckNull( "type", type );
            return String.Concat( type.FullName, ", ", type.Module.Assembly.GetName().Name );
        }

        /// <summary>
        /// 反序列化 <see cref="Type"/>，这里不使用内核加速
        /// </summary>
        /// <param name="typeString"></param>
        /// <returns></returns>
        public static Type DeserializeType( string typeString )
        {
            ArgumentValidation.CheckNull( "typeString", typeString );
            return Type.GetType( typeString );
        }

        /// <summary>
        /// 反序列化枚举数据，这里不使用内核加速
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumString"></param>
        /// <returns></returns>
        public static T DeserializeEnum<T>( string enumString )
        {
            return (T) Enum.Parse( typeof (T), enumString );
        }
    }
}

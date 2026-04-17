// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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

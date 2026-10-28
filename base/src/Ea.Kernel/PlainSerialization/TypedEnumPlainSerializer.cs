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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Properties;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TypedEnumPlainSerializer : AbstractPlainSerializer<TypedEnum>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, TypedEnum value)
        {
            return string.Concat(value.Value.ToString(), '@', GetManager(kernel).GetId(value.Value.GetType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override TypedEnum Deserialize(Kernel kernel, string text)
        {
            int splitterIndex = text.IndexOf('@');
            string name = text.Substring(0, splitterIndex);
            return new TypedEnum(Enum.Parse(GetManager(kernel).GetType(text.Substring(splitterIndex + 1)), name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static EnumTypeIdManager GetManager(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<EnumTypeIdManager>(delegate { return new EnumTypeIdManager(kernel); });
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class EnumTypeIdManager
        {
            private readonly Dictionary<string, Type> idTypes = new Dictionary<string, Type>();
            private readonly Dictionary<Type, string> typeIds = new Dictionary<Type, string>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public EnumTypeIdManager(Kernel kernel)
            {
                Expression expression = Expression.And(new TypeIsEnumExpression(), new TypeAttributeExpression(typeof (GuidAttribute), false));
                foreach (Type type in kernel.Extension.Get(expression).Types)
                {
                    string id = Plain.Serialize(kernel.GetTypeId(type));
                    idTypes.Add(id, type);
                    typeIds.Add(type, id);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="type"></param>
            /// <returns></returns>
            public string GetId(Type type)
            {
                try
                {
                    return typeIds[type];
                }
                catch(KeyNotFoundException ex)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_PlainSerialization_TypedEnumPlainSerializer_NotFoundByType, type), ex);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public Type GetType(string id)
            {
                try
                {
                    return idTypes[id];
                }
                catch (KeyNotFoundException ex)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_PlainSerialization_TypedEnumPlainSerializer_NotFoundById, id), ex);
                }
            }
        }
    }
}

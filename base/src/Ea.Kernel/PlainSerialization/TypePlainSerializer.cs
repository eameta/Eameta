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
using Ea.Extensive;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TypePlainSerializer : AbstractPlainSerializer<Type>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, Type value)
        {
            return Plain.Serialize( value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override Type Deserialize( Kernel kernel, string text )
        {
            string[] segments = text.Split(',');
            string typeName = segments[0].Trim();
            string assemblyName = segments[1].Trim();
            Type type;

            type = BaseTypeUtil.GetType(typeName);
            if (type != null)
            {
                return type;
            }

            Addin addin;
            if (kernel.Addin.TryGet(assemblyName, out addin))
            {
                // 插件内按名称查找
                type = addin.GetType(typeName, false);
                if (type != null)
                {
                    return type;
                }

                if (segments.Length == 3)
                {
                    // 插件内按typeId查找
                    Comb typeId = Plain.DeserializeComb(segments[2].Trim());
                    if (addin.TryGetType(typeId, out type))
                    {
                        return type;
                    }
                }
            }

            if (segments.Length == 3)
            {
                // 在所有插件中查找时需要用到
                Comb typeId = Plain.DeserializeComb(segments[2].Trim());
                // 在所有插件中按typeId查找
                foreach (Addin otherAddin in kernel.Addin.Addins)
                {
                    if (addin.TryGetType(typeId, out type))
                    {
                        return type;
                    }
                }
            }
            else if (segments.Length == 2)
            {
                return Type.GetType(text);
            }

            throw new PlainSerializationException($"Cannot deserialize \"{text}\" to type.");
        }
    }
}

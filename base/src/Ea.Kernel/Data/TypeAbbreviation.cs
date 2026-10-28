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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Ea.Concurrent;
using Ea.Properties;
using Ea.Security;

namespace Ea.Data
{
    /// <summary>
    /// 类型缩写提供器，注意这里不使用Kernel，是为了尽量减少不必要的依赖
    /// </summary>
    public static class TypeAbbreviation
    {
        private readonly static string[] Abbres;
        private static readonly ConcurrentDictionary<Type, string> OtherAbbres; 

        static TypeAbbreviation()
        {
            Abbres = new string[(int) BaseType.Other];
            Abbres[(int)BaseType.Boolean] = "bool";
            Abbres[(int)BaseType.Byte] = "byte";
            Abbres[(int)BaseType.Char] = "char";
            Abbres[(int)BaseType.DateTime] = "datetime";
            Abbres[(int)BaseType.Decimal] = "decimal";
            Abbres[(int)BaseType.Double] = "double";
            Abbres[(int)BaseType.Comb] = "comb";
            Abbres[(int)BaseType.Int16] = "short";
            Abbres[(int)BaseType.Int32] = "int";
            Abbres[(int)BaseType.Int64] = "long";
            Abbres[(int)BaseType.SByte] = "sbyte";
            Abbres[(int)BaseType.Single] = "single";
            Abbres[(int)BaseType.String] = "string";
            Abbres[(int)BaseType.UInt16] = "ushort";
            Abbres[(int)BaseType.UInt32] = "uint";
            Abbres[(int)BaseType.UInt64] = "ulong";
            Abbres[(int)BaseType.DataKey] = "datakey";

            OtherAbbres = new ConcurrentDictionary<Type, string>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetAbbreviation(Type type)
        {
            Debug.Assert(type != null);
            ArgumentValidation.CheckNull(nameof(type), type);

            BaseType baseType = BaseTypeUtil.GetBaseType(type);
            return baseType != BaseType.Other ? Abbres[(int) baseType] : OtherAbbres.GetOrAdd(type, delegate { return BuildOtherAbbr(type); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string BuildOtherAbbr(Type type)
        {
            Debug.Assert(type != null);

            if (type == BaseTypeUtil.TypeObject)
            {
                return "object";
            }

            // 基本类型数组
            if (type.IsArray)
            {
                BaseType baseType = BaseTypeUtil.GetBaseType(type.GetElementType());
                if (baseType != BaseType.Other)
                {
                    // 数组末尾加
                    return $"{Abbres[(int)baseType]}s";
                }
            }

            // 优先用缩写特征定义的缩写
            object[] attrs = type.GetCustomAttributes(typeof (TypeAbbreviationAttribute), false);
            if(attrs.Length > 0)
            {
                string abbr = ((TypeAbbreviationAttribute) attrs[0]).Abbr;
                CheckAbbr(type, abbr);
                return abbr;
            }

            // 其次用类型的Comb
            Comb typeId;
            if (Util.TryGetTypeFixedId(type, out typeId))
            {
                return string.Concat("T", typeId);
            }

            // 根据类全名计算Hash值
            return string.Concat("H", HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, Plain.Serialize(type)));
        }

        /// <summary>
        /// 检查缩写格式
        /// </summary>
        /// <param name="type"></param>
        /// <param name="abbr"></param>
        private static void CheckAbbr(Type type, string abbr)
        {
            if (string.IsNullOrEmpty(abbr))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_TypeAbbreviation_AbbrIsNullOrEmpty, type));
            }

            foreach (char chr in abbr)
            {
                if (!char.IsLetterOrDigit(chr))
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_TypeAbbreviation_AbbrInvalidFormat, type, abbr));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal static void ReleaseCache()
        {
            OtherAbbres.Clear();
        }
    }
}

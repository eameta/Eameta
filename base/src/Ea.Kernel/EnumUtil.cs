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
using System.Globalization;
using Ea.Expressive;
using Ea.Extensive;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class EnumUtil
    {
        /// <summary>
        /// 是否是单值位枚举
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsSingleFlag(object value)
        {
            if (value == null)
            {
                return false;
            }

            int intValue = (int) value;
            if (intValue <= 0)
            {
                return false;
            }

            int t = intValue;
            while (t > 0 && (t & 1) == 0)
            {
                t = t >> 1;
            }

            return (t == 1);
        }

        #region 切分位枚举值

        /// <summary>
        /// 切分指定位枚举值为单值集合（结果不包括0值）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static List<object> Split(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);

            List<object> results = new List<object>();
            Type enumType = value.GetType();
            int intValue = (int) value;
            foreach(object single in InternalGetSingles(enumType))
            {
                if (((int)single & intValue) > 0)
                {
                    results.Add(single);
                }
            }
            return results;
        }

        /// <summary>
        /// 切分指定位枚举值为单值集合
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static List<T> Split<T>(T value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);

            List<T> results = new List<T>();
            int intValue = (int)(object)value;
            foreach (T single in InternalGetSingles<T>())
            {
                if (((int)(object)single & intValue) > 0)
                {
                    results.Add(single);
                }
            }
            return results;
        }

        #endregion

        #region 合并位枚举值

        /// <summary>
        /// 合并位枚举值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static T Combine<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            int intValue = 0;
            foreach(T item in enumerable)
            {
                intValue += (int)(object)item;
            }
            return (T) Enum.ToObject(typeof (T), intValue);
        }

        #endregion

        #region 分析位枚举值

        /// <summary>
        /// 获取指定枚举类型的所有单值位枚举，并按枚举值顺序排列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static List<T> GetSingles<T>()
        {
            List<T> results = InternalGetSingles<T>();
            results.Sort(delegate(T value1, T value2) { return Comparer<int>.Default.Compare((int) (object) value1, (int) (object) value2); });
            return results;
        }


        /// <summary>
        /// 获取指定枚举类型的所有单值位枚举，并按枚举值逆序排列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static List<T> GetSinglesReverse<T>()
        {
            List<T> results = InternalGetSingles<T>();
            results.Sort(delegate(T value1, T value2) { return Comparer<int>.Default.Compare((int) (object) value2, (int) (object) value1); });
            return results;
        }

        /// <summary>
        /// 获取指定枚举类型的所有单值位枚举，并按枚举值顺序排列
        /// </summary>
        /// <param name="enumType"></param>
        /// <returns></returns>
        public static List<object> GetSingles(Type enumType)
        {
            ArgumentValidation.CheckNull(nameof(enumType), enumType);
            List<object> results = InternalGetSingles(enumType);
            results.Sort(delegate(object value1, object value2) { return Comparer<int>.Default.Compare((int)value1, (int)value2); });
            return results;
        }

        #region 分析位枚举值 - 内部方法

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        internal static List<T> InternalGetSingles<T>()
        {
            Type type = typeof (T);
            if (!type.IsEnum)
            {
                throw new NotSupportedException(string.Format("{0} is not Enum.", type));
            }

            if (!Util.ContainsAttribute<FlagsAttribute>(type, false))
            {
                throw new NotSupportedException(string.Format("{0} is not Flags Enum.", type));
            }

            List<T> results = new List<T>();
            foreach (object value in Enum.GetValues(type))
            {
                if (IsSingleFlag(value))
                {
                    results.Add((T) value);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static List<object> InternalGetSingles(Type type)
        {
            if (!type.IsEnum)
            {
                throw new NotSupportedException(string.Format("{0} is not Enum.", type));
            }

            if (!Util.ContainsAttribute<FlagsAttribute>(type, false))
            {
                throw new NotSupportedException(string.Format("{0} is not Flags Enum.", type));
            }

            List<object> results = new List<object>();
            foreach (object value in Enum.GetValues(type))
            {
                if (IsSingleFlag(value))
                {
                    results.Add(value);
                }
            }
            return results;
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object[] GetValuesOrSingleValues(Type type)
        {
            if (type.GetCustomAttributes(typeof(FlagsAttribute), false).Length > 0)
            {
                return InternalGetSingles(type).ToArray();
            }

            Array array = type.GetEnumValues();
            object[] results = new object[array.Length];
            array.CopyTo(results, 0);
            return results;
        }

        /// <summary>
        /// 判断Type是否为位枚举（底层仍为反射，但更轻量）
        /// </summary>
        public static bool IsFlagsEnum(this Type type)
        {
            if (type == null || !type.IsEnum)
                return false;

            // IsDefined：仅判断特性是否存在，不创建特性实例，性能略优
            return type.IsDefined(typeof(FlagsAttribute), inherit: false);
        }
    }
}
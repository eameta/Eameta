using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 布尔值工具
    /// </summary>
    public static class BooleanUtil
    {
        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="meaning"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetDisplayName(Kernel kernel, BooleanMeaning meaning, bool value)
        {
            return kernel.Resource.GetEnumRes(meaning, value ? Plain.TRUE_LITERAL : Plain.FALSE_LITERAL);
        }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="propertyName"></param>
        /// <param name="value"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string GetDisplayName<T>(Kernel kernel, string propertyName, bool value)
        {
            return kernel.Resource.GetPropertyRes(typeof(T), propertyName, value ? Plain.TRUE_LITERAL : Plain.FALSE_LITERAL);
        }
    }
}

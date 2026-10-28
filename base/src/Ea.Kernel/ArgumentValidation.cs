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
using System.Text.RegularExpressions;
using Ea.Expressive;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class ArgumentValidation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        public static void CheckNull(string argName, object value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        public static void CheckEmpty(string argName, string value)
        {
            if (String.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="expression"></param>
        public static void CheckEmpty(string argName, Expression expression)
        {
            if (Expression.IsNullOrEmpty(expression))
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="dataKey"></param>
        public static void CheckEmpty(string argName, DataKey dataKey)
        {
            if (dataKey.IsEmpty)
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="comb"></param>
        public static void CheckEmpty(string argName, Comb comb)
        {
            if (comb == Comb.Empty)
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="dataKey"></param>
        public static void CheckEntityEmpty(string argName, DataKey dataKey)
        {
            if (dataKey.IsEntityEmpty)
            {
                throw new ArgumentNullException(string.Format(Resources.Ex_Ea_ArgumentValidation_Null, argName), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        /// <param name="maxLength"></param>
        public static void CheckStringLength(string argName, string value, int maxLength)
        {
            if (value.Length > maxLength)
            {
                throw new ArgumentOutOfRangeException(string.Format(Resources.Ex_Ea_ArgumentValidation_StringLengthIsTooLong, argName, value.Length, maxLength), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public static void CheckRange(string argName, int value, int min, int max)
        {
            if (value > max)
            {
                throw new ArgumentOutOfRangeException(argName, Formatter.String(Resources.Ex_Ea_ArgumentValidation_IntValueOutOfRangeUpperLimit, argName, value, max));
            }

            if (value < min)
            {
                throw new ArgumentOutOfRangeException(argName, Formatter.String(Resources.Ex_Ea_ArgumentValidation_IntValueOutOfRangeLowerLimit, argName, value, min));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public static void CheckRange(string argName, DateTime value, DateTime min, DateTime max)
        {
            if (value > max)
            {
                throw new ArgumentOutOfRangeException(argName, Formatter.String(Resources.Ex_Ea_ArgumentValidation_IntValueOutOfRangeUpperLimit, argName, value, max));
            }

            if (value < min)
            {
                throw new ArgumentOutOfRangeException(argName, Formatter.String(Resources.Ex_Ea_ArgumentValidation_IntValueOutOfRangeLowerLimit, argName, value, min));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="except"></param>
        /// <param name="actual"></param>
        public static void CheckEqual(string argName, string except, string actual)
        {
            if (except != actual)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_ArgumentValidation_AreEqual, argName, except, actual), argName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="except"></param>
        /// <param name="actual"></param>
        public static void CheckEqual(string argName, int except, int actual)
        {
            if (except != actual)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_ArgumentValidation_AreEqual, argName, except, actual), argName);
            }
        }

        #region 验证变量名称

        /// <summary>
        /// 
        /// </summary>
        private static readonly Regex VariableNameRegex = new Regex("^[a-zA-Z][_a-zA-Z0-9]*$", RegexOptions.Compiled);

        /// <summary>
        /// 检查变量名称是否合法
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static bool IsVariableName(string variableName)
        {
            return !String.IsNullOrEmpty(variableName) && VariableNameRegex.IsMatch(variableName);
        }

        /// <summary>
        /// 检查变量名称是否合法，不合法时抛出异常
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static void CheckVariableName(string argName, string variableName)
        {
            if (String.IsNullOrEmpty(variableName))
            {
                throw new ArgumentNullException(argName);
            }

            if (!VariableNameRegex.IsMatch(variableName))
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_ArgumentValidation_InvalidVariableName, argName, variableName), argName);
            }
        }

        #endregion
    }
}
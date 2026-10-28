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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 
    /// </summary>
    public static class NumberUtil
    {
        private const string DigitArab = "0123456789";
        private const string DigitCN = "零壹贰叁肆伍陆柒捌玖";
        private const string units = " 拾佰仟万拾佰仟亿拾佰仟万拾佰仟";

        /// <summary>
        /// 转换成中文
        /// </summary>
        /// <param name="money"></param>
        /// <returns></returns>
        public static string ToRmb(decimal money)
        {
            string integer;
            string _decimal;
            if (!SplitByDot(Math.Abs(money).ToString("0.00"), out integer, out _decimal))
            {
                return String.Empty;
            }

            StringBuilder sb = new StringBuilder();
            if (money < 0)
            {
                sb.Append("负");
            }

            if (integer != "0")
            {
                AppendIntegerCN(sb, integer);
                sb.Append("元");
            }
            else if (_decimal == "00")
            {
                sb.Append("零元");
            }

            if (_decimal == "00")
            {
                sb.Append("整");
            }
            else
            {
                AppendDecimalCN(sb, _decimal);
            }

            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToCnInt(int value)
        {
            string integer = value.ToString();

            StringBuilder sb = new StringBuilder();
            if (value < 0)
            {
                sb.Append("负");
            }

            if (integer != "0")
            {
                AppendIntegerCN(sb, integer);
            }
            else
            {
                sb.Append("零");
            }

            return sb.ToString();
        }

        /// <summary>
        /// 根据小数点分割成整数部分和小数部分
        /// </summary>
        /// <param name="value"></param>
        /// <param name="integer"></param>
        /// <param name="_decimal"></param>
        /// <returns></returns>
        private static bool SplitByDot(string value, out string integer, out string _decimal)
        {
            // 最大数值不允许超过一亿亿
            if (value.Length > 16)
            {
                integer = null;
                _decimal = null;
                return false;
            }

            string[] values = value.Split('.');
            integer = values[0];
            _decimal = values[1];
            return true;
        }

        /// <summary>
        /// 整数部分转中文
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="integer"></param>
        /// <returns></returns>
        private static StringBuilder AppendIntegerCN(StringBuilder sb, string integer)
        {
            // 先反转，从个位开始添加
            char[] chars = integer.ToCharArray();
            Array.Reverse(chars);

            // 加零标志位，遇到零是否应该添加
            bool allowAddZero = false;
            StringBuilder reverseString = new StringBuilder();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == '0')
                {
                    ProcessZero(allowAddZero, chars, i, reverseString);
                    allowAddZero = false;
                    continue;
                }

                // 添加单位, 元位特殊处理
                if (i != 0)
                {
                    reverseString.Append(units[i]);
                }
                reverseString.Append(DigitCN[DigitArab.IndexOf(chars[i])]);
                allowAddZero = true;
            }

            for (int i = reverseString.Length - 1; i >= 0; i--)
            {
                sb.Append(reverseString[i]);
            }
            return sb;
        }

        /// <summary>
        /// 零值处理
        /// </summary>
        /// <param name="allowAddZero"></param>
        /// <param name="chars"></param>
        /// <param name="index"></param>
        /// <param name="sb"></param>
        /// <remarks>
        /// 如果特殊位，判断高三位(拾、佰、仟)是否都为零，如果有数字，特殊位必须填中文
        /// 如果之前已经添加"零",不需重复添加
        /// </remarks>
        private static void ProcessZero(bool allowAddZero, char[] chars, int index, StringBuilder sb)
        {
            // 关键位特殊处理：万、亿、万亿
            if (index == 4 || index == 8 || index == 13)
            {
                if (chars[index + 1] == '0' && chars[index + 2] == '0' && chars[index + 3] == '0')
                {
                    return;
                }
                sb.Append(units[index]);
                return;
            }

            if (allowAddZero)
                sb.Append(DigitCN[0]);
        }

        /// <summary>
        /// 小数位处理
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="_decimal"></param>
        private static void AppendDecimalCN(StringBuilder sb, string _decimal)
        {
            if (_decimal[0] != '0')
            {
                sb.Append(DigitCN[DigitArab.IndexOf(_decimal[0])] + "角");
            }
            else
            {
                sb.Append(DigitCN[0]);
            }
            if (_decimal[1] != '0')
            {
                sb.Append(DigitCN[DigitArab.IndexOf(_decimal[1])] + "分");
            }
        }
    }
}

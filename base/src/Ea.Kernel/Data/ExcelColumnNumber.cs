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
using System.Drawing;
using System.Globalization;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExcelColumnNumber
    {
        private const int DIGITS_COUNT = 26;
        private static readonly char[] CHARS = {  
                                                                  'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M',
                                                                  'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
                                                              };

        private readonly char[] numbers;

        /// <summary>
        /// 初始化
        /// </summary>
        public ExcelColumnNumber()
            : this(0)
        {
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="value"></param>
        public ExcelColumnNumber(int value)
        {
            ArgumentValidation.CheckRange(nameof(value), value, 0, Int32.MaxValue);

            if (value < DIGITS_COUNT)
            {
                numbers = new char[] { CHARS[value] };
                return;
            }

            int length = 0;

            char[] buffer = new char[10];
            while (true)
            {
                int digit = buffer.Length - (++length);
                buffer[digit] = CHARS[value % DIGITS_COUNT];
                if ((value = value / DIGITS_COUNT) < 1)
                {
                    if (length > 0)
                    {
                        // 最后一位进行调整，将A作为1处理（即最后一位偏移B->A）
                        buffer[digit] = (char)(buffer[digit] - 1);
                    }
                    break;
                }
            }

            numbers = new String(buffer).Trim('\0').ToCharArray();
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="text"></param>
        public ExcelColumnNumber(string text)
        {
            if (text != null)
            {
                numbers = text.ToUpper(CultureInfo.InvariantCulture).ToCharArray();
            }
        }

        /// <summary>
        /// 转换为十进制数
        /// </summary>
        /// <returns></returns>
        public int ToDecimal()
        {
            int digit = numbers.Length - 1;

            // 特殊处理一位的情况
            if (digit == 0)
            {
                return CharToInt(numbers[0], false);
            }

            int result = 0;
            bool first = true;
            foreach (char chr in numbers)
            {
                if (first)
                {
                    first = false;
                    result += Power(digit) * CharToInt(chr, true);
                }
                else
                {
                    result += Power(digit) * CharToInt(chr, false);
                }
                digit--;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="digit"></param>
        /// <returns></returns>
        private static int Power(int digit)
        {
            if (digit == 0)
            {
                return 1;
            }
            if (digit == 1)
            {
                return DIGITS_COUNT;
            }

            int result = 1;
            for (int i = 0; i < digit; i++)
            {
                result *= DIGITS_COUNT;
            }
            return result;
        }

        /// <summary>
        /// 字符串
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return (new string(numbers)).TrimStart('0');
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <param name="max">是否是最大位（最大位将A视为1）</param>
        /// <returns></returns>
        private static int CharToInt(char c, bool max)
        {
            int asciiCode = c;
            return max ? asciiCode - 64 : asciiCode - 65;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="excelPosition"></param>
        /// <returns></returns>
        public static Point ToPoint(string excelPosition)
        {
            excelPosition = excelPosition?.Trim();
            ArgumentValidation.CheckEmpty(nameof(excelPosition), excelPosition);

            string column = String.Empty;
            int position = 0;
            do
            {
                char chr = excelPosition[position];
                if (char.IsLetter(chr))
                {
                    column += chr;
                }
                else
                {
                    break;
                }
                position++;
            } while (position < excelPosition.Length);

            return new Point(Plain.DeserializeInt32(excelPosition[position..]), new ExcelColumnNumber(column).ToDecimal());
        }
    }
}

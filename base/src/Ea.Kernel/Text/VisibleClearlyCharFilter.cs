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

namespace Ea.Text
{
    /// <summary>
    /// 可见的、明确的字符的过滤器，参考亚马逊的 SKU 系统要求字符必须是可打印、无歧义的。https://www.coderbusy.com/archives/3865.html
    /// </summary>
    public sealed class VisibleClearlyCharFilter : ICharFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public bool IsInvalid(char c)
        {
            return IsInvalidImpl(c);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        private static bool IsInvalidImpl(char c)
        {
            switch (c)
            {
                // 零宽字符
                case (char)0x200B: // 零宽空格 (ZWSP)
                case (char)0x200C: // 零宽非连接符 (ZWNJ)
                case (char)0x200D: // 零宽连接符 (ZWJ)
                case (char)0xFEFF: // BOM (零宽无内容字符)
                    return true;
                // 各种特殊空格
                case (char)0x00A0: // 不间断空格 (NBSP)
                case (char)0x1680: // Ogham 空格
                case (char)0x2000: // En Quad (恰好空格)
                case (char)0x2001: // Em Quad (六分之一空格)
                case (char)0x2002: // En Space (四分之一空格)
                case (char)0x2003: // Em Space (半空格)
                case (char)0x2004: // Three-Per-Em Space (1/3 空格)
                case (char)0x2005: // Four-Per-Em Space (1/5 空格)
                case (char)0x2006: // Six-Per-Em Space (1/6 空格)
                case (char)0x2007: // Figure Space (细空格)
                case (char)0x2008: // Punctuation Space (标点空格)
                case (char)0x2009: // Thin Space (薄空格)
                case (char)0x200A: // Hair Space (极薄空格)
                case (char)0x200E: // Left-To-Right Mark (LTR Mark, 左到右标记)
                case (char)0x202F: // Narrow NBSP (窄不间断空格)
                case (char)0x205F: // Medium Mathematical Space (中间空格)
                case (char)0x3000: // Ideographic Space (全角空格)
                    return true;
                // 行/段落分隔符
                case (char)0x2028: // 行分隔符
                case (char)0x2029: // 段落分隔符
                    return true;
                // ASCII 控制字符（0x00-0x1F, 0x7F）
                case <= (char)0x1F:
                case (char)0x7F: // DEL 字符
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static bool IsValid(char c)
        {
            return !IsInvalidImpl(c);
        }

        /// <summary>
        /// 过滤字符串中的不可见字符（注意：空格是可见字符）
        /// </summary>
        /// <param name="chars"></param>
        /// <returns></returns>
        public static string FilterChars(string chars)
        {
            if (string.IsNullOrEmpty(chars))
            {
                return chars;
            }

            // 第一次遍历：检查是否有无效字符，并统计有效字符数
            int validCount = 0;
            bool hasInvalid = false;
            for (int i = 0; i < chars.Length; i++)
            {
                if (IsInvalidImpl(chars[i]))
                {
                    hasInvalid = true;
                }
                else
                {
                    validCount++;
                }
            }

            if (!hasInvalid)
                return chars;

            const int MaxStackAlloc = 256; // 字符串小于这个值时，避免堆分配

            if (chars.Length <= MaxStackAlloc)
            {
                Span<char> buffer = stackalloc char[chars.Length];
                int writeIndex = 0;

                for (int i = 0; i < chars.Length; i++)
                {
                    char c = chars[i];
                    if (!IsInvalidImpl(c))
                    {
                        buffer[writeIndex++] = c;
                    }
                }

                return writeIndex == chars.Length ? chars : new string(buffer.Slice(0, writeIndex));
            }
            else
            {
                // 第二次遍历：构建结果字符串
                return String.Create(validCount, chars, (span, source) =>
                {
                    int writeIndex = 0;
                    for (int i = 0; i < source.Length; i++)
                    {
                        char c = source[i];
                        if (!IsInvalidImpl(c))
                        {
                            span[writeIndex++] = c;
                        }
                    }
                });
            }
        }
    }
}

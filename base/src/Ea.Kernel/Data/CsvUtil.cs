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

namespace Ea.Data
{
    /// <summary>
    /// 逗号分隔值工具
    /// </summary>
    /// <remarks>
    /// <para>CSV逗号分隔值文件（Comma Separated value）规则：</para>
    /// <para>1. 开头不留空，以行为单位。</para>
    /// <para>2. 可含或不含列名，含列名则居文件第一行。</para>
    /// <para>3. 一行数据不垮行，无空行。</para>
    /// <para>4. 以半角符号，作分隔符，列为空也要表达其存在。</para>
    /// <para>5. 列内容如存在半角逗号（即,）则用半角引号（即""）将该字段值包含起来。</para>
    /// <para>6. 列内容如存在半角引号（即"）则应替换成半角双引号（""）转义。</para>
    /// <para>7. 文件读写时引号，逗号操作规则互逆。</para>
    /// <para>8. 内码格式不限，可为ASCII、Unicode或者其他。</para>
    /// <para>9. 仅有一列，且为空字符串时，表示为""；而空字符串则分隔为空数组。</para>
    /// <para>10. null为空值null，如果仅有null字符串，则用引号（即"）包括起来。</para>
    /// <para>补充1. 列内容的第一个字符为半角引号，则必须将该字段值用半角引号包含起来。</para>
    /// <para>补充2. 列内容的第一个字符不为半角引用，其它字符的半角引号可以不做特殊处理（金山表格的处理方式，而Office Excel则是一律包括起来）。</para>
    /// </remarks>
    public sealed class CsvUtil
    {
        /// <summary>
        /// 分割字符串为字符串数组
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string[] Split(string text)
        {
            return InternalSplit(',', '"', text);
        }

        /// <summary>
        /// 连接字符串数组为字符串
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static string Join(string[] array)
        {
            return InternalJoin(',', '"', "\"", "\"\"", array);
        }

        #region 分割字符串或组合字符串

        /// <summary>
        /// 分割字符串为字符串数组
        /// </summary>
        /// <param name="splitter"></param>
        /// <param name="quote"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static string[] InternalSplit(char splitter, char quote, string text)
        {
            const char eof = '\0';

            if (text == null)
            {
                return null;
            }

            if (text.Length == 0)
            {
                return new string[0];
            }
            else if (text.Length == 2 && text[0] == quote && text[1] == quote)
            {
                return new string[] { string.Empty };
            }

            List<string> results = new List<string>();
            List<char> buffer = new List<char>();
            bool quoted = false;
            char previous = eof;
            int length = text.Length;
            for (int i = 0; i < length; i++)
            {
                char chr = text[i];
                if (splitter == chr)
                {
                    if (quoted)
                    {
                        if (previous == quote)
                        {
                            // 表明引用结束
                            results.Add(new string(buffer.ToArray()));
                            buffer.Clear();
                            previous = eof;
                            quoted = false;
                        }
                        else
                        {
                            buffer.Add(chr);
                            previous = chr;
                        }
                    }
                    else
                    {
                        results.Add(new string(buffer.ToArray()));
                        buffer.Clear();
                        previous = eof;
                    }
                }
                else if (quote == chr)
                {
                    if (quoted)
                    {
                        if (previous == quote)
                        {
                            // 引用情况下，出现连续两个引号，忽略第一个
                            buffer.Add(chr);
                            previous = eof;
                        }
                        else
                        {
                            // 引用情况下出现一个引用，先忽略掉（因为无法判断是连续两个引号，还是引用结束）
                            previous = chr;
                        }
                    }
                    else
                    {
                        if (previous == eof)
                        {
                            // 本列的第一个字符为引号，判断为引用型列
                            quoted = true;
                        }
                        else
                        {
                            // 非首字符为引号，处理为普通引号
                            buffer.Add(chr);
                            previous = chr;
                        }
                    }
                }
                else
                {
                    buffer.Add(chr);
                    previous = chr;
                }
            }

            // 处理最后一段
            if (quoted)
            {
                if (previous == quote)
                {
                    results.Add(new string(buffer.ToArray()));
                }
                else
                {
                    // 格式异常
                    throw new ArgumentException(text);
                }
            }
            else
            {
                results.Add(new string(buffer.ToArray()));
            }

            return results.ToArray();
        }

        /// <summary>
        /// 连接字符串数组为字符串
        /// </summary>
        /// <param name="splitter"></param>
        /// <param name="quote"></param>
        /// <param name="quoteString"></param>
        /// <param name="quoteQuoteString"></param>
        /// <param name="array"></param>
        /// <returns></returns>
        internal static string InternalJoin(char splitter, char quote, string quoteString, string quoteQuoteString, string[] array)
        {
#if DEBUG
            Debug.AssertIsNotNull(quoteString);
            Debug.AssertIsNotNull(quoteQuoteString);
#endif

            if (array == null)
            {
                return null;
            }
            else if (array.Length == 0)
            {
                return string.Empty;
            }
            else if (array.Length == 1 && string.IsNullOrEmpty(array[0]))
            {
                return new string(quote, 2);
            }

            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach (string item in array)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(splitter);
                }

                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }

                if (item.IndexOf(splitter) >= 0)
                {
                    if (item.IndexOf(quote) >= 0)
                    {
                        builder.Append(quote).Append(item.Replace(quoteString, quoteQuoteString)).Append(quote);
                    }
                    else
                    {
                        builder.Append(quote).Append(item).Append(quote);
                    }
                }
                else if (item[0] == quote)
                {
                    builder.Append(quote).Append(item.Replace(quoteString, quoteQuoteString)).Append(quote);
                }
                else
                {
                    builder.Append(item);
                }
            }
            return builder.ToString();
        }

        #endregion
    }
}

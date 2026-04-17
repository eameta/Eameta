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

namespace Ea.Text;

/// <summary>
/// 去掉css和js中的注释、空白，保留换行
/// </summary>
public static class SimpleMinifier
{
    /// <summary>
    /// 去掉css和js中的注释、空白，保留换行
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    public static string Minify(string code)
    {
        if (string.IsNullOrEmpty(code))
            return code;

        var result = new StringBuilder(code.Length);
        bool inSingleQuote = false;
        bool inDoubleQuote = false;
        bool inRegexLiteral = false;
        char lastMeaningfulChar = '\n'; // 模拟上一个有意义的 token（初始为行首）

        for (int i = 0; i < code.Length; i++)
        {
            char c = code[i];

            // 1. 正则字面量内部
            if (inRegexLiteral)
            {
                result.Append(c);
                if (c == '/' && (i == 0 || code[i - 1] != '\\'))
                {
                    inRegexLiteral = false;
                    lastMeaningfulChar = '/';
                }
                else if (c == '\n' || c == '\r')
                {
                    // 正则不能跨行，但为安全退出状态
                    inRegexLiteral = false;
                    lastMeaningfulChar = c;
                }
                continue;
            }

            // 2. 单引号字符串
            if (inSingleQuote)
            {
                result.Append(c);
                if (c == '\'' && (i == 0 || code[i - 1] != '\\'))
                {
                    inSingleQuote = false;
                    lastMeaningfulChar = '\'';
                }
                continue;
            }

            // 3. 双引号字符串
            if (inDoubleQuote)
            {
                result.Append(c);
                if (c == '"' && (i == 0 || code[i - 1] != '\\'))
                {
                    inDoubleQuote = false;
                    lastMeaningfulChar = '"';
                }
                continue;
            }

            // 4. 处理 /
            if (c == '/' && i + 1 < code.Length)
            {
                char next = code[i + 1];

                // 多行注释 /* ... */
                if (next == '*')
                {
                    i += 2; // skip '/*'
                    bool closed = false;
                    while (i < code.Length)
                    {
                        if (code[i] == '*' && i + 1 < code.Length && code[i + 1] == '/')
                        {
                            i++; // skip '/'
                            closed = true;
                            break;
                        }
                        i++;
                    }
                    if (!closed)
                    {
                        // 注释未闭合，按原样保留？这里保守跳过
                    }
                    // 不输出注释内容，lastMeaningfulChar 不变
                    continue;
                }

                // 如果上下文允许，视为正则字面量
                if (IsRegexContext(lastMeaningfulChar))
                {
                    inRegexLiteral = true;
                    result.Append('/');
                    lastMeaningfulChar = '/';
                    continue;
                }

                // 单行注释 // ...
                if (next == '/')
                {
                    // 跳过直到行尾
                    i += 2; // skip '//'
                    while (i < code.Length)
                    {
                        char ch = code[i];
                        if (ch == '\n' || ch == '\r')
                        {
                            // 保留换行符（统一为 \n）
                            if (ch == '\r' && i + 1 < code.Length && code[i + 1] == '\n')
                            {
                                result.Append('\n');
                                i++; // skip \n
                            }
                            else
                            {
                                result.Append(ch);
                            }
                            lastMeaningfulChar = '\n';
                            break;
                        }
                        i++;
                    }
                    continue;
                }

                // 普通除法
                result.Append('/');
                lastMeaningfulChar = '/';
                continue;
            }

            // 5. 引号开始
            if (c == '\'')
            {
                inSingleQuote = true;
                result.Append('\'');
                lastMeaningfulChar = '\'';
                continue;
            }

            if (c == '"')
            {
                inDoubleQuote = true;
                result.Append('"');
                lastMeaningfulChar = '"';
                continue;
            }

            // 6. 换行符：合并连续换行为一个
            if (c == '\n')
            {
                if (result.Length == 0 || result[result.Length - 1] != '\n')
                {
                    result.Append('\n');
                }
                lastMeaningfulChar = '\n';
                continue;
            }

            if (c == '\r')
            {
                // 统一转为 \n，并跳过可能的 \n
                if (i + 1 < code.Length && code[i + 1] == '\n')
                {
                    i++; // skip \n
                }
                if (result.Length == 0 || result[result.Length - 1] != '\n')
                {
                    result.Append('\n');
                }
                lastMeaningfulChar = '\n';
                continue;
            }

            // 7. 空白字符（空格、制表符等）
            if (char.IsWhiteSpace(c))
            {
                // 只在需要时加一个空格（避免行首/行尾/连续空格）
                if (result.Length > 0)
                {
                    char last = result[result.Length - 1];
                    if (last != ' ' && last != '\n')
                    {
                        result.Append(' ');
                    }
                }
                // 不更新 lastMeaningfulChar（空白无意义）
                continue;
            }

            // 8. 普通字符
            result.Append(c);
            lastMeaningfulChar = c;
        }

        // 清理首尾空白和空行
        string output = result.ToString();
        output = TrimLeadingAndTrailingNewlinesAndSpaces(output);
        return output;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="c"></param>
    /// <returns></returns>
    private static bool IsRegexContext(char c)
    {
        // 这些字符后可能出现正则字面量
        switch (c)
        {
            case '\n':
            case '(':
            case '[':
            case '{':
            case '=':
            case ',':
            case ':':
            case '?':
            case '!':
            case '&':
            case '|':
            case '+':
            case '-':
            case '~':
            case '%':
            case '*':
            case '/':
            case '<':
            case '>':
            case ';':
            case '\0':
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private static string TrimLeadingAndTrailingNewlinesAndSpaces(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        int start = 0;
        int end = input.Length - 1;

        while (start <= end && (input[start] == ' ' || input[start] == '\n' || input[start] == '\r' || input[start] == '\t'))
            start++;

        while (end >= start && (input[end] == ' ' || input[end] == '\n' || input[end] == '\r' || input[end] == '\t'))
            end--;

        return start <= end ? input.Substring(start, end - start + 1) : "";
    }
}
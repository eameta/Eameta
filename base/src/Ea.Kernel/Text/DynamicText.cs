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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Text;

/// <summary>
/// 动态文本，支持表达式估值
/// </summary>
public sealed class DynamicText : IEnumerable<DynamicTextSegment>
{
    private readonly List<DynamicTextSegment> segments = new List<DynamicTextSegment>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="text"></param>
    public DynamicText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            segments.Add(new DynamicTextPlainSegment(text));
            return;
        }

        var plainBuffer = new StringBuilder();
        int i = 0;
        while (i < text.Length)
        {
            // 检查是否是转义序列
            if (text[i] == '\\' && i + 1 < text.Length)
            {
                char next = text[i + 1];
                if (next == '<' && i + 2 < text.Length && text[i + 2] == '%')
                {
                    // 处理 \<%
                    plainBuffer.Append("<%");
                    i += 3; // 跳过 \, <, %
                    continue;
                }
                else if (next == '%' && i + 2 < text.Length && text[i + 2] == '>')
                {
                    // 处理 \%>
                    plainBuffer.Append("%>");
                    i += 3;
                    continue;
                }
                // 否则，\ 是普通字符（或转义其他字符，保留 \）
            }

            // 检查是否是动态块开始
            if (i + 1 < text.Length && text[i] == '<' && text[i + 1] == '%')
            {
                // 先 flush plain buffer
                if (plainBuffer.Length > 0)
                {
                    segments.Add(new DynamicTextPlainSegment(plainBuffer.ToString()));
                    plainBuffer.Clear();
                }

                // 寻找结束 %>
                int endIndex = text.IndexOf("%>", i + 2);
                if (endIndex == -1)
                {
                    // 未闭合，视为普通文本（或抛异常）
                    plainBuffer.Append(text.Substring(i));
                    break;
                }

                string expr = text.Substring(i + 2, endIndex - (i + 2));
                segments.Add(new DynamicTextExpressionSegment(expr));
                i = endIndex + 2;
                continue;
            }

            // 普通字符
            plainBuffer.Append(text[i]);
            i++;
        }

        // flush remaining
        if (plainBuffer.Length > 0)
        {
            segments.Add(new DynamicTextPlainSegment(plainBuffer.ToString()));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get { return segments.Count; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public string Evaluate(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);

        MemoryStream stream = new();
        EvaluateToImpl(runningContext, expressionContext, EncodingWithoutBom.Utf8, stream);
        // 直接从内存流获取字节数组并转为字符串
        return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
    }

    /// <summary>
    /// 估值并写入流中
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="encoding"></param>
    /// <param name="output"></param>
    public void EvaluateTo(IRunningContext runningContext, ExpressionContext expressionContext, Encoding encoding, Stream output)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
        ArgumentValidation.CheckNull(nameof(output), output);
        EvaluateToImpl(runningContext, expressionContext, encoding ?? EncodingWithoutBom.Utf8, output);
    }

    /// <summary>
    /// 估值并写入流中
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="encoding"></param>
    /// <param name="output"></param>
    private void EvaluateToImpl(IRunningContext runningContext, ExpressionContext expressionContext, Encoding encoding, Stream output)
    {
        using StreamWriter writer = new StreamWriter(output, encoding, bufferSize: 4096, leaveOpen: true);
        foreach (DynamicTextSegment segment in this)
        {
            segment.InternalEvaluate(runningContext, expressionContext, writer);
        }
        writer.Flush();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public DynamicTextSegment GetLastSegment()
    {
        return segments.Count > 0 ? segments[segments.Count - 1] : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        StringBuilder builder = new StringBuilder();
        foreach (DynamicTextSegment segment in this)
        {
            builder.Append(segment);
        }
        return builder.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<DynamicTextSegment> IEnumerable<DynamicTextSegment>.GetEnumerator()
    {
        return segments.GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return segments.GetEnumerator();
    }

    /// <summary>
    /// 是否含有表达式
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static bool ContainsExpression(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        int i = 0;
        int len = text.Length;

        while (i < len)
        {
            // 检查转义：如果当前是 \，跳过下一个字符（无论是什么）
            if (text[i] == '\\' && i + 1 < len)
            {
                i += 2; // 跳过 \ 和下一个字符
                continue;
            }

            // 检查是否是 <% 起始（且不是转义的）
            if (i + 1 < len && text[i] == '<' && text[i + 1] == '%')
            {
                // 找到起始，现在向后找 %>
                int searchStart = i + 2;
                int endIndex = text.IndexOf("%>", searchStart);
                if (endIndex != -1)
                {
                    // 找到闭合标签，说明存在动态内容
                    return true;
                }
                else
                {
                    // 未闭合，视为普通文本，继续（或直接 break）
                    break;
                }
            }

            i++;
        }

        return false;
    }
}

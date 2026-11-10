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

namespace Ea.Text;

/// <summary>
/// 动态文本，支持表达式估值和 foreach 重复片段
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
        ParseText(text, 0, text?.Length ?? 0, segments);
    }

    /// <summary>
    /// 由已解析的片段创建动态文本（用于嵌套片段）
    /// </summary>
    /// <param name="items"></param>
    private DynamicText(List<DynamicTextSegment> items)
    {
        if (items != null)
        {
            segments.AddRange(items);
        }
    }

    #region 解析

    /// <summary>
    /// 解析指定范围内的文本
    /// </summary>
    /// <param name="text">完整文本</param>
    /// <param name="start">起始位置</param>
    /// <param name="end">结束位置（不含）</param>
    /// <param name="output">解析结果</param>
    private static void ParseText(string text, int start, int end, List<DynamicTextSegment> output)
    {
        ArgumentValidation.CheckNull(nameof(output), output);

        if (string.IsNullOrEmpty(text))
        {
            output.Add(new DynamicTextPlainSegment(text));
            return;
        }

        StringBuilder plainBuffer = new StringBuilder();
        int i = start;
        while (i < end)
        {
            // 检查是否是转义序列
            if (text[i] == '\\' && i + 1 < end)
            {
                char next = text[i + 1];
                if (next == '<' && i + 2 < end && text[i + 2] == '%')
                {
                    // 处理 \<%
                    plainBuffer.Append("<%");
                    i += 3; // 跳过 \, <, %
                    continue;
                }
                else if (next == '%' && i + 2 < end && text[i + 2] == '>')
                {
                    // 处理 \%>
                    plainBuffer.Append("%>");
                    i += 3;
                    continue;
                }
                // 否则，\ 是普通字符（或转义其他字符，保留 \）
            }

            // 检查是否是动态块开始
            if (i + 1 < end && text[i] == '<' && text[i + 1] == '%')
            {
                int tagEnd = text.IndexOf("%>", i + 2, StringComparison.Ordinal);
                if (tagEnd < 0 || tagEnd >= end)
                {
                    // 范围内未闭合，视为普通文本
                    plainBuffer.Append(text.Substring(i, end - i));
                    i = end;
                    break;
                }

                string rawTag = text.Substring(i + 2, tagEnd - (i + 2));
                string tag = rawTag.Trim();
                DynamicTextControlKind kind = DynamicTextControlTag.GetKind(tag);
                if (kind != DynamicTextControlKind.None)
                {
                    // 控制标签
                    FlushPlain(plainBuffer, output);

                    if (kind != DynamicTextControlKind.Foreach)
                    {
                        DynamicTextControlTag.ValidateTag(tag, kind);
                        throw new FormatStringException($"意外的控制标签：<%{tag}%>。");
                    }

                    DynamicTextRepeatHeader header = DynamicTextRepeatHeader.Parse(tag);
                    int bodyStart = tagEnd + 2;
                    DynamicTextControlTag.FindRepeatBounds(text, bodyStart, end, tag, out int elseStart, out int elseEnd, out int closeStart, out int closeEnd);

                    List<DynamicTextSegment> bodySegments = new List<DynamicTextSegment>();
                    ParseText(text, bodyStart, elseStart >= 0 ? elseStart : closeStart, bodySegments);
                    DynamicText body = new DynamicText(bodySegments);

                    DynamicText emptyBody = null;
                    if (elseStart >= 0)
                    {
                        List<DynamicTextSegment> emptySegments = new List<DynamicTextSegment>();
                        ParseText(text, elseEnd, closeStart, emptySegments);
                        emptyBody = new DynamicText(emptySegments);
                    }

                    output.Add(new DynamicTextRepeatSegment(header.Expression, header.ItemName, header.TableName, header.Separator, body, emptyBody));
                    i = closeEnd;
                    continue;
                }

                // 表达式
                FlushPlain(plainBuffer, output);
                output.Add(new DynamicTextExpressionSegment(rawTag));
                i = tagEnd + 2;
                continue;
            }

            // 普通字符
            plainBuffer.Append(text[i]);
            i++;
        }

        FlushPlain(plainBuffer, output);
    }

    /// <summary>
    /// 将普通文本缓冲区写出为片段
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="output"></param>
    private static void FlushPlain(StringBuilder buffer, List<DynamicTextSegment> output)
    {
        if (buffer.Length > 0)
        {
            output.Add(new DynamicTextPlainSegment(buffer.ToString()));
            buffer.Clear();
        }
    }

    #endregion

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
        InternalEvaluateTo(runningContext, expressionContext, writer);
        writer.Flush();
    }

    /// <summary>
    /// 估值并写入指定的文本写入器（供嵌套片段复用）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="writer"></param>
    internal void InternalEvaluateTo(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
    {
        ArgumentValidation.CheckNull(nameof(writer), writer);
        foreach (DynamicTextSegment segment in segments)
        {
            segment.InternalEvaluate(runningContext, expressionContext, writer);
        }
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

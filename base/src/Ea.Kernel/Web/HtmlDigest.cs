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

using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
public static class HtmlDigest
{
    /// <summary>
    /// 读取HTML摘要内容
    /// </summary>
    /// <param name="html"></param>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string Digest(string html, int length)
    {
        if (string.IsNullOrEmpty(html))
        {
            return html;
        }

        ArgumentValidation.CheckRange(nameof(length), length, 1, Int32.MaxValue);
        return InnerDigest(html, length);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="html"></param>
    /// <param name="length"></param>
    /// <returns></returns>
    private static string InnerDigest(string html, int length)
    {
        HtmlDocument htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(html);

        StringBuilder builder = new StringBuilder();
        bool breakFlag = false, previousWhiteSpace = false;
        InnerDigest(htmlDoc.DocumentNode, builder, length, ref previousWhiteSpace, ref breakFlag);
        return builder.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="currentNode"></param>
    /// <param name="length"></param>
    /// <param name="builder"></param>
    /// <param name="previousWhiteSpace"></param>
    /// <param name="breakFlag"></param>
    private static void InnerDigest(HtmlNode currentNode, StringBuilder builder, int length, ref bool previousWhiteSpace, ref bool breakFlag)
    {
        if (breakFlag)
        {
            return;
        }

        if (currentNode.NodeType == HtmlNodeType.Comment)
        {
            return;
        }
        else if (currentNode.NodeType == HtmlNodeType.Element)
        {
            // 忽略这两个标签
            if (new string[] { "script", "head" }.Contains(currentNode.Name))
            {
                return;
            }
        }

        if (currentNode.HasChildNodes)
        {
            foreach (HtmlNode child in currentNode.ChildNodes)
            {
                InnerDigest(child, builder, length, ref previousWhiteSpace, ref breakFlag);
                if (breakFlag)
                {
                    return;
                }
            }
        }
        else
        {
            string text = ShrinkWhiteSpace(currentNode.InnerText, ref previousWhiteSpace);
            int totalLength = builder.Length + text.Length;
            if (totalLength <= length)
            {
                builder.Append(text);
            }
            else
            {
                if (totalLength > length)
                {
                    text = text.Substring(0, length - builder.Length);
                }
                builder.Append(text);
                breakFlag = true;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="text"></param>
    /// <param name="previousWhiteSpace"></param>
    /// <returns></returns>
    private static string ShrinkWhiteSpace(string text, ref bool previousWhiteSpace)
    {
        if (String.IsNullOrEmpty(text))
        {
            return text;
        }

        text = HttpUtility.HtmlDecode(text);
        if (String.IsNullOrEmpty(text))
        {
            return text;
        }

        StringBuilder builder = new StringBuilder();
        bool space = previousWhiteSpace;
        foreach (char chr in text)
        {
            if (char.IsWhiteSpace(chr))
            {
                if (space)
                {
                    // 忽略一个以上的空白
                    continue;
                }
                else
                {
                    builder.Append(' ');
                    space = true;
                }
            }
            else
            {
                builder.Append(chr);
                space = false;
            }
        }

        previousWhiteSpace = space;

        return builder.ToString();
    }
}

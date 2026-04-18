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
using Markdig;
using Markdig.Syntax;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 1, ArgOptional = 1)]
public class MarkdownToRenderableHtmlExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "MarkdownToRenderableHtml";

    /// <summary>
    /// 
    /// </summary>
    public MarkdownToRenderableHtmlExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="markdown"></param>
    public MarkdownToRenderableHtmlExpression(Expression markdown) : base(markdown)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="markdown"></param>
    /// <param name="isFullPath"></param>
    public MarkdownToRenderableHtmlExpression(Expression markdown, Expression isFullPath) : base(markdown, isFullPath)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Markdown
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression IsFullPath
    {
        get { return Children.Count > 1 ? Children[1] : null; }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override string Token
    {
        get { return TOKEN; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override Expression Create()
    {
        return new MarkdownToRenderableHtmlExpression();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="resultType"></param>
    /// <returns></returns>
    protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
    {
        string markdown = Markdown.Evaluate<string>(runningContext, expressionContext);
        if (string.IsNullOrEmpty(markdown))
        {
            return markdown;
        }

        HttpRequest httpRequest = HttpContext.PeepCurrent().Request;

        bool isFullPath = false;
        if (IsFullPath != null)
        {
            isFullPath = IsFullPath.Evaluate<bool>(runningContext, expressionContext);
        }

        markdown = new MarkdownProcessor(runningContext, httpRequest).StorableToRenderable(markdown, isFullPath);
        MarkdownDocument markdownDocument = Markdig.Markdown.Parse(markdown, MarkdownUtil.Pipeline);
        return markdownDocument.ToHtml(MarkdownUtil.Pipeline);
    }
}

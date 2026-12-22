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

using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Renderers.Html.Inlines;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
public static class MarkdownUtil
{
    private static readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
        .UseEmphasisExtras()
        .UseListExtras()
        .UseGridTables()
        .UsePipeTables()
        .UseDiagrams()
        .UseBootstrap()
        .UseAlertBlocks()
        .UseFigures()
        .UseFooters()
        .UseFootnotes()
        .UseMathematics()
        .Build();

    /// <summary>
    /// 
    /// </summary>
    public static MarkdownPipeline Pipeline
    {
        get => pipeline;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static HtmlRenderer CreateHtmlRenderer(TextWriter writer)
    {
        // 创建HTML渲染器，并替换默认的链接渲染器
        var htmlRenderer = new HtmlRenderer(writer);
        Pipeline.Setup(htmlRenderer);
        htmlRenderer.ObjectRenderers.Replace<LinkInlineRenderer>(new CustomLinkRenderer());
        htmlRenderer.ObjectRenderers.Replace<CodeBlockRenderer>(new LineNumbersCodeBlockRenderer());
        return htmlRenderer;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="request"></param>
    /// <param name="local">强制使用本地地址</param>
    /// <param name="writer"></param>
    /// <param name="storableMarkdown"></param>
    /// <param name="withIsland">是否在内部地址上附加数据岛标识（仅编辑时需要，查看场合不应附加）</param>
    public static void HtmlRender(IRunningContext runningContext, HttpRequest request, bool local, TextWriter writer, string storableMarkdown, bool withIsland = false)
    {
        string renderable = new MarkdownProcessor(runningContext, request, local, withIsland).StorableToRenderable(storableMarkdown);
        MarkdownDocument markdownDocument = Markdown.Parse(renderable, Pipeline);
        CreateHtmlRenderer(writer).Render(markdownDocument);
    }

    /// <summary>
    /// 转换markdown为html（文件不强制使用本地地址）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="request"></param>
    /// <param name="markdown"></param>
    /// <returns></returns>
    public static string ToHtml(IRunningContext runningContext, HttpRequest request, string markdown)
    {
        if (string.IsNullOrEmpty(markdown))
        {
            return markdown;
        }

        EncodingStringWriter writer = new EncodingStringWriter();
        HtmlRender(runningContext, request, false, writer, markdown);
        return writer.ToString();
    }

    #region 自定义链接渲染器

    /// <summary>
    /// 自定义链接渲染器：区分内部/外部链接处理
    /// </summary>
    private sealed class CustomLinkRenderer : HtmlObjectRenderer<LinkInline>
    {
        private static readonly LinkInlineRenderer DefaultRender = new LinkInlineRenderer();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="renderer"></param>
        /// <param name="link"></param>
        protected override void Write(HtmlRenderer renderer, LinkInline link)
        {
            // 空链接直接返回（避免异常）
            if (link.Url == null)
            {
                renderer.WriteChildren(link);
                return;
            }

            // 如果是图片链接，渲染为 <img>
            if (link.IsImage)
            {
                DefaultRender.Write(renderer, link);
                return;
            }

            // 核心：判断链接类型（内部/外部）
            bool isInternalLink = link.Url.StartsWith("/", StringComparison.Ordinal);
            bool isExternalHttpLink = link.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                                  || link.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            // 开始渲染<a>标签
            renderer.Write("<a href=\"");
            renderer.WriteEscapeUrl(link.Url); // 转义URL特殊字符（如&、空格）
            renderer.Write("\"");

            // 渲染title属性（如果有）
            if (!string.IsNullOrEmpty(link.Title))
            {
                renderer.Write(" title=\"");
                renderer.WriteEscape(link.Title);
                renderer.Write("\"");
            }

            // 外部HTTP/HTTPS链接：添加target和rel属性
            if (isExternalHttpLink)
            {
                renderer.Write(" target=\"_blank\" rel=\"noopener noreferrer\"");
            }

            // 内部链接/其他协议链接：无额外属性（常规处理）

            // 闭合<a>标签开头，渲染链接文本，闭合</a>
            renderer.Write(">");
            renderer.WriteChildren(link); // 渲染链接显示文本（如"关于我们"）
            renderer.Write("</a>");
        }
    }

    #endregion

    #region 自定义代码块渲染器

    /// <summary>
    /// 
    /// </summary>
    private class LineNumbersCodeBlockRenderer : HtmlObjectRenderer<FencedCodeBlock>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="renderer"></param>
        /// <param name="obj"></param>
        protected override void Write(HtmlRenderer renderer, FencedCodeBlock obj)
        {
            // 获取语言（如 "bash", "csharp"）
            var language = obj.Info?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";

            // pre 也必须带 language- 类：Prism 的 pre[class*=language-] 规则依赖它提供
            // 内边距、底色与 overflow:auto。缺了这个类，长代码行既不换行也不滚动，
            // 会溢出卡片/面板把页面撑宽。
            if (!string.IsNullOrEmpty(language))
            {
                renderer.Write("<pre class=\"line-numbers language-");
                renderer.WriteEscape(language);
                renderer.Write("\">");
            }
            else
            {
                // 无语言的围栏代码块没有 Prism 样式可命中，由 prism.css 中
                // pre.line-numbers 的兜底规则提供同样的代码框与横向滚动。
                renderer.Write("<pre class=\"line-numbers\">");
            }

            // 写入 <code class="language-xxx">
            if (!string.IsNullOrEmpty(language))
            {
                renderer.Write("<code class=\"language-");
                renderer.WriteEscape(language);
                renderer.Write("\">");
            }
            else
            {
                renderer.Write("<code>");
            }

            // 转义并写入代码内容
            renderer.WriteEscape(obj.Lines.ToString());

            // 关闭标签
            renderer.WriteLine("</code></pre>");
        }
    }

    #endregion
}

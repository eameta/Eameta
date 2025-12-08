using Ea.Expressive;
using Markdig;
using Markdig.Syntax;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
public static class MarkdownUtil
{
    private static readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UsePipeTables()
        .UseDiagrams()
        .UseBootstrap()
        .UseAlertBlocks()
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
    /// <param name="runningContext"></param>
    /// <param name="markdown"></param>
    /// <param name="isFullPath"></param>
    /// <returns></returns>
    public static string ToRenderable(IRunningContext runningContext, string markdown, bool isFullPath)
    {
        if (string.IsNullOrEmpty(markdown))
        {
            return markdown;
        }

        HttpRequest httpRequest = HttpContext.PeepCurrent().Request;

        markdown = new MarkdownProcessor(runningContext, httpRequest).StorableToRenderable(markdown, isFullPath);
        MarkdownDocument markdownDocument = Markdown.Parse(markdown, MarkdownUtil.Pipeline);
        return markdownDocument.ToHtml(MarkdownUtil.Pipeline);
    }
}

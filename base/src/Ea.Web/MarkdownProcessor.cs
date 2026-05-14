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

using Ea.Data.FileStoring;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Data.File;
using Markdig;
using Markdig.Renderers.Normalize;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Ea.Web
{
    /// <summary>
    /// Markdown处理器，负责将Markdown在可存储格式和可呈现（可编辑与可查看）格式之间转换
    /// </summary>
    public sealed class MarkdownProcessor
    {
        private readonly string pathBase;
        private readonly string islandParameterName;
        private readonly IRunningContext runningContext;
        private readonly HttpRequest httpRequest;
        private readonly BentityFileBentitySpec bentitySpec;
        // 强制使用本地地址
        private readonly bool local;

        /// <summary>
        /// Markdown处理器
        /// </summary>
        /// <param name="runningContext"></param>
        public MarkdownProcessor(IRunningContext runningContext): this(runningContext, null, false)
        {
        }

        /// <summary>
        /// Markdown处理器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        public MarkdownProcessor(IRunningContext runningContext, HttpRequest httpRequest) : this(runningContext, httpRequest, false)
        {
        }

        /// <summary>
        /// Markdown处理器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest">可以为空，用于非web环境</param>
        /// <param name="local">强制使用本地地址（编辑时不适合转换成外部地址，不方便转换成存储格式）</param>
        public MarkdownProcessor(IRunningContext runningContext, HttpRequest httpRequest, bool local)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            islandParameterName = WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName;
            this.runningContext = runningContext;
            this.httpRequest = httpRequest;
            this.local = local;
            pathBase = httpRequest?.PathBase ?? string.Empty;
            bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        private static string FixMarkdownOutput(string content)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            // 移除末尾的链接定义残留
            content = Regex.Replace(content, @"\s*\[\s*[^\]]*\s*\]\s*:\s*$", "", RegexOptions.Multiline);
            return content.TrimEnd();
        }

        #region 转换为可存储格式

        /// <summary>
        /// 转换为可存储格式
        /// </summary>
        /// <param name="renderableContent">可呈现或可编辑内容</param>
        /// <returns></returns>
        public string RenderableToStorable(string renderableContent)
        {
            if (String.IsNullOrEmpty(renderableContent))
            {
                return renderableContent;
            }

            MarkdownDocument doc = Markdown.Parse(renderableContent, MarkdownUtil.Pipeline);

            foreach(Block block in doc.AsEnumerable())
            {
                if (block is ParagraphBlock { Inline: { } } paragraphBlock)
                {
                    foreach (var inline in paragraphBlock.Inline)
                    {
                        if (inline is LinkInline linkInline)
                        {
                            linkInline.Url = UnresolveUrl(linkInline.Url);
                        }
                    }
                }
            }

            using (var writer = new StringWriter())
            {
                var render = new NormalizeRenderer(writer);
                render.Render(doc);
                return FixMarkdownOutput(writer.ToString());
            }
        }

        /// <summary>
        /// 反解析Url，将呈现型的url转换为可存储格式的url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private string UnresolveUrl(string url)
        {
            if (string.IsNullOrEmpty(url)
                || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || url.Contains("://", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            if (url.StartsWith(pathBase, StringComparison.InvariantCultureIgnoreCase))
            {
                SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url.Substring(pathBase.Length));
                urlBuilder.Remove(islandParameterName);
                return "~" + urlBuilder.ToUrl(runningContext);
            }
            return url;
        }

        #endregion

        #region 转换为可呈现格式

        /// <summary>
        /// 转换可存储类型为可呈现（可编辑与可查看）格式
        /// </summary>
        /// <param name="storableContent"></param>
        /// <returns></returns>
        public string StorableToRenderable(string storableContent)
        {
            return StorableToRenderable(storableContent, false);
        }

        /// <summary>
        /// 转换可存储类型为可呈现（可编辑与可查看）格式
        /// </summary>
        /// <param name="storableContent"></param>
        /// <param name="isFullPath">使用完全路径（即包含协议头和域名）</param>
        /// <returns></returns>
        public string StorableToRenderable(string storableContent, bool isFullPath)
        {
            if (String.IsNullOrEmpty(storableContent))
            {
                return storableContent;
            }

            MarkdownDocument doc = Markdown.Parse(storableContent, MarkdownUtil.Pipeline);
            UrlResolver urlResolver = new UrlResolver(runningContext, httpRequest, bentitySpec, islandParameterName, isFullPath, local);
            foreach (Block block in doc.AsEnumerable())
            {
                if (block is ParagraphBlock { Inline: { } } paragraphBlock)
                {
                    foreach (var inline in paragraphBlock.Inline)
                    {
                        if (inline is LinkInline linkInline)
                        {
                            linkInline.Url = urlResolver.Resolve(linkInline.Url);
                        }
                    }
                }
            }

            using (var writer = new StringWriter())
            {
                var render = new NormalizeRenderer(writer);
                render.Render(doc);
                return FixMarkdownOutput(writer.ToString());
            }
        }

        #region Url解析器

        /// <summary>
        /// Url解析器
        /// </summary>
        private sealed class UrlResolver
        {
            private readonly IRunningContext runningContext;
            private readonly BentityFileBentitySpec bentitySpec;
            private readonly DataIslandInquiry inquiry;
            private readonly string pathBase;
            private readonly string islandParameterName;
            // 强制使用本地地址
            private readonly bool local;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="httpRequest"></param>
            /// <param name="bentitySpec"></param>
            /// <param name="islandParameterName"></param>
            /// <param name="isFullPath"></param>
            /// <param name="local"></param>
            public UrlResolver(IRunningContext runningContext, HttpRequest httpRequest, BentityFileBentitySpec bentitySpec, string islandParameterName, bool isFullPath, bool local)
            {
                this.runningContext = runningContext;
                this.bentitySpec = bentitySpec;
                this.islandParameterName = islandParameterName;
                IDataIsland dataIsland = runningContext.NullSafeGetDataIsland();
                if (dataIsland != null)
                {
                    inquiry = new DataIslandInquiry(dataIsland);
                }
                this.local = local;

                if (isFullPath)
                {
                    // 优先使用全局设置上的互联网地址
                    pathBase = ApplicationCustom.Get(runningContext).InternetUrl;
                    if (string.IsNullOrEmpty(pathBase))
                    {
                        // 尝试通过HttpRequest获取完全地址
                        if (httpRequest != null)
                        {
                            pathBase = $"{httpRequest.Raw.Scheme}://{httpRequest.Raw.Host}{httpRequest.PathBase}";
                        }

                        if (string.IsNullOrEmpty(pathBase))
                        {
                            // 提示需要在全局设置中设置互联网地址
                            pathBase = "/---please_set_application_internet_url---";
                        }
                    }
                }
                else if (httpRequest != null)
                {
                    pathBase = httpRequest.PathBase;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="attachment"></param>
            /// <returns></returns>
            private bool TryGetAttachment(Comb id, out Edata attachment)
            {
                DataKey dataKey = new DataKey(bentitySpec.Bentity.Entity.Sn, id);
                if (inquiry != null)
                {
                    if (inquiry.TryGet(runningContext, dataKey, false, out attachment))
                    {
                        return true;
                    }
                }

                return Inquiry.TryGet(runningContext, dataKey, out attachment);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="relativeUrl"></param>
            /// <returns></returns>
            public string Resolve(string relativeUrl)
            {
                if (relativeUrl.StartsWith("~/ea.web.data.file.fileget?id=", StringComparison.OrdinalIgnoreCase))
                {
                    // 符合条件，按本地附件处理
                    SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(relativeUrl);
                    Comb attachmentId = urlBuilder.Get<Comb>(runningContext.Kernel, FileGet.PARAM_DATA_ID);
                    Edata attachment;
                    if (TryGetAttachment(attachmentId, out attachment))
                    {
                        return FileGet.CreateUrl(runningContext, attachment, local: local).ToAbsoluteUrl(runningContext, pathBase);
                    }
                }

                string url;
                try
                {
                    url = HttpRequest.ResolveUrl(runningContext, relativeUrl, pathBase);
                }
                catch
                {
                    return relativeUrl;
                }

                try
                {
                    SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url);
                    if (inquiry != null && url.StartsWith("/"))
                    {
                        urlBuilder.Add(islandParameterName, runningContext.GetDataIsland().Id);
                    }
                    // 已经处理过路径，所以简单转换即可
                    return urlBuilder.ToUrl(runningContext);
                }
                catch
                {
                    return url;
                }
            }
        }

        #endregion

        #endregion
    }
}

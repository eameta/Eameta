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
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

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
        // 是否在内部地址上附加数据岛标识（仅编辑时需要，用于取得编辑过程中已上传但尚未保存的图片）
        private readonly bool withIsland;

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
        /// <param name="withIsland">是否在内部地址上附加数据岛标识（仅编辑时需要，用于取得编辑过程中已上传但尚未保存的图片；查看场合不应附加）</param>
        public MarkdownProcessor(IRunningContext runningContext, HttpRequest httpRequest, bool local, bool withIsland = false)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            islandParameterName = WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName;
            this.runningContext = runningContext;
            this.httpRequest = httpRequest;
            this.local = local;
            this.withIsland = withIsland;
            pathBase = httpRequest?.PathBase ?? string.Empty;
            bentitySpec = runningContext.Kernel.Status == KernelStatus.Normal
                ? BentitySpec.Get<BentityFileBentitySpec>(runningContext)
                : null;
        }

        /// <summary>
        /// 正则替换 Markdown 中的 URL（链接 & 图片）
        /// </summary>
        private static string ReplaceUrls(string markdown, Func<string, string> urlHandler)
        {
            if (string.IsNullOrEmpty(markdown))
                return markdown;

            // 链接 [text](url)
            markdown = Regex.Replace(
                markdown,
                @"\[(?<text>[^\]]*)\]\((?<url>[^""\s)]+)(?:\s+""(?<title>[^""]*)"")?\)",
                m =>
                {
                    string text = m.Groups["text"].Value;
                    string rawUrl = m.Groups["url"].Value;
                    string newUrl = urlHandler(rawUrl);
                    string titlePart = m.Groups["title"].Success ? $" \"{m.Groups["title"].Value}\"" : string.Empty;
                    return $"[{text}]({newUrl}{titlePart})";
                },
                RegexOptions.Compiled);

            // 图片 ![alt](url)
            markdown = Regex.Replace(
                markdown,
                @"!\[(?<alt>[^\]]*)\]\((?<url>[^""\s)]+)(?:\s+""(?<title>[^""]*)"")?\)",
                m =>
                {
                    string alt = m.Groups["alt"].Value;
                    string rawUrl = m.Groups["url"].Value;
                    string newUrl = urlHandler(rawUrl);
                    string titlePart = m.Groups["title"].Success ? $" \"{m.Groups["title"].Value}\"" : string.Empty;
                    return $"![{alt}]({newUrl}{titlePart})";
                },
                RegexOptions.Compiled);

            return markdown;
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

            return ReplaceUrls(renderableContent, UnresolveUrl);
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

            // 无虚拟目录的情况
            if (string.IsNullOrEmpty(pathBase))
            {
                if (url.StartsWith("/", StringComparison.InvariantCultureIgnoreCase))
                {
                    SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url);
                    urlBuilder.Remove(islandParameterName);
                    return "~" + urlBuilder.ToUrl(runningContext);
                }
            }
            else
            {
                // 有虚拟目录的情况，url以虚拟目录开头
                if (url.StartsWith(pathBase, StringComparison.InvariantCultureIgnoreCase))
                {
                    SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url.Substring(pathBase.Length));
                    urlBuilder.Remove(islandParameterName);
                    return "~" + urlBuilder.ToUrl(runningContext);
                }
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

            var resolver = new UrlResolver(runningContext, httpRequest, bentitySpec, islandParameterName, isFullPath, local, withIsland);
            return ReplaceUrls(storableContent, resolver.Resolve);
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
            // 是否在内部地址上附加数据岛标识（仅编辑时需要）
            private readonly bool withIsland;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="httpRequest"></param>
            /// <param name="bentitySpec"></param>
            /// <param name="islandParameterName"></param>
            /// <param name="isFullPath"></param>
            /// <param name="local"></param>
            /// <param name="withIsland"></param>
            public UrlResolver(IRunningContext runningContext, HttpRequest httpRequest, BentityFileBentitySpec bentitySpec, string islandParameterName, bool isFullPath, bool local, bool withIsland)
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
                this.withIsland = withIsland;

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
                if (bentitySpec == null)
                {
                    attachment = null;
                    return false;
                }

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
                    if (TryGetAttachment(attachmentId, out Edata attachment))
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
                    if (withIsland && inquiry != null && url.StartsWith("/"))
                    {
                        // 仅编辑时需要：让内部地址带上数据岛标识，以便取得编辑过程中已上传但尚未保存的图片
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

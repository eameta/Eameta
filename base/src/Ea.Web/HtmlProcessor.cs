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
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Web
{
    /// <summary>
    /// HTML处理器，负责将HTML在可存储格式和可呈现（可编辑与可查看）格式之间转换
    /// </summary>
    public sealed class HtmlProcessor
    {
        private static readonly Regex IMG_SRC_REGEX = new Regex(@"src[ ]*=[ ]*""(?<url>[^""]+)""", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex A_HREF_REGEX = new Regex(@"href[ ]*=[ ]*""(?<url>[^""]+)""", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly string pathBase;
        private readonly string islandParameterName;
        private readonly IRunningContext runningContext;
        private readonly HttpRequest httpRequest;
        private readonly BentityFileBentitySpec bentitySpec;

        /// <summary>
        /// HTML处理器
        /// </summary>
        /// <param name="httpRequest"></param>
        public HtmlProcessor(IRunningContext runningContext, HttpRequest httpRequest)
        {
            islandParameterName = WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName;
            this.runningContext = runningContext;
            this.httpRequest = httpRequest;
            pathBase = httpRequest.PathBase;
            bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
        }

        /// <summary>
        /// 转换HTML为可存储格式
        /// </summary>
        /// <param name="html"></param>
        /// <returns></returns>
        public string ToStorable(string html)
        {
            if (String.IsNullOrEmpty(html))
            {
                return html;
            }
            return RegexReplace(html, UnresolveUrl);
        }

        /// <summary>
        /// 反解析Url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private string UnresolveUrl(string url)
        {
            if (url.StartsWith(pathBase, StringComparison.InvariantCultureIgnoreCase))
            {
                SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url.Substring(pathBase.Length));
                urlBuilder.Remove(islandParameterName);
                return "~" + urlBuilder.ToUrl(runningContext);
            }
            return url;
        }

        /// <summary>
        /// 转换HTML为可呈现（可编辑与可查看）格式
        /// </summary>
        /// <param name="html"></param>
        /// <returns></returns>
        public string ToRenderable(string html)
        {
            if (String.IsNullOrEmpty(html))
            {
                return html;
            }
            return RegexReplace(html, new UrlResolver(runningContext, httpRequest, bentitySpec, pathBase, islandParameterName).Resolve);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="html"></param>
        /// <param name="urlHandler"></param>
        /// <returns></returns>
        public static string RegexReplace(string html, Func<string, string> urlHandler)
        {
            html = A_HREF_REGEX.Replace(html, delegate (Match match) { return MatchEvaluateA(match, urlHandler); });
            html = IMG_SRC_REGEX.Replace(html, delegate (Match match) { return MatchEvaluateImg(match, urlHandler); });
            return html;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <param name="urlHandler"></param>
        /// <returns></returns>
        private static string MatchEvaluateA(Match match, Func<string, string> urlHandler)
        {
            string url = match.Groups["url"].Value;
            url = url.Trim();
            return String.Concat("href=\"", urlHandler(url), "\"");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="match"></param>
        /// <param name="urlHandler"></param>
        /// <returns></returns>
        private static string MatchEvaluateImg(Match match, Func<string, string> urlHandler)
        {
            string url = match.Groups["url"].Value;
            url = url.Trim();
            return String.Concat("src=\"", urlHandler(url), "\"");
        }

        #region Url解析器

        /// <summary>
        /// Url解析器
        /// </summary>
        private sealed class UrlResolver
        {
            private HttpRequest httpRequest;
            IRunningContext runningContext;
            private BentityFileBentitySpec bentitySpec;
            private DataIslandInquiry inquiry;
            private string pathBase;
            private string islandParameterName;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="httpRequest"></param>
            /// <param name="bentitySpec"></param>
            /// <param name="pathBase"></param>
            /// <param name="islandParameterName"></param>
            public UrlResolver(IRunningContext runningContext, HttpRequest httpRequest, BentityFileBentitySpec bentitySpec, string pathBase, string islandParameterName)
            {
                this.runningContext = runningContext;
                this.httpRequest = httpRequest;
                this.bentitySpec = bentitySpec;
                this.pathBase = pathBase;
                this.islandParameterName = islandParameterName;
                IDataIsland dataIsland = runningContext.NullSafeGetDataIsland();
                if (dataIsland != null)
                {
                    inquiry = new DataIslandInquiry(dataIsland);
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
                        return FileGet.CreateUrl(runningContext, attachment, false).ToAbsoluteUrl(runningContext, pathBase);
                    }
                }

                string url;
                try
                {
                    url = httpRequest.ResolveUrl(runningContext, relativeUrl);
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
                    return urlBuilder.ToAbsoluteUrl(runningContext, pathBase);
                }
                catch
                {
                    return url;
                }
            }
        }

        #endregion
    }
}

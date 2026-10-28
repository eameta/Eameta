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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Ea.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

namespace Ea.Web.Static
{
    /// <summary>
    /// 返回 wwwroot/ea 下平台生成的静态资源（见 <see cref="StaticResourcePublisher"/>）：
    /// 按请求的 Accept-Encoding 优先下发同名预压缩文件（.br、.gz），没有预压缩文件或客户端不接受压缩时下发原文件。
    /// <para>
    /// 这些文件名含内容 Hash、内容不可变，故直接下发一年期强缓存，并给出 ETag 以支持条件请求。
    /// 只处理 /ea 前缀的 GET、HEAD 请求（带 Range 的请求交给后续的静态文件中间件），其余请求直接放行。
    /// </para>
    /// </summary>
    public sealed class StaticResourceMiddleware
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 强缓存响应头（文件名含内容 Hash，内容不可变）
        /// </summary>
        private const string CACHE_CONTROL_VALUE = "public,max-age=31536000,immutable";

        /// <summary>
        /// 静态资源目录（URL 前缀）
        /// </summary>
        private static readonly PathString directoryPath = new PathString("/" + StaticResourcePublisher.DIRECTORY_NAME);

        private readonly RequestDelegate next;
        private readonly string directory;
        private readonly IContentTypeProvider contentTypeProvider;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="next"></param>
        /// <param name="rootDirectory">wwwroot 的物理目录</param>
        /// <param name="contentTypeProvider"></param>
        public StaticResourceMiddleware(RequestDelegate next, string rootDirectory, IContentTypeProvider contentTypeProvider)
        {
            ArgumentValidation.CheckNull(nameof(next), next);
            ArgumentValidation.CheckNull(nameof(contentTypeProvider), contentTypeProvider);

            this.next = next;
            this.contentTypeProvider = contentTypeProvider;
            directory = string.IsNullOrEmpty(rootDirectory) ? null : Path.Combine(rootDirectory, StaticResourcePublisher.DIRECTORY_NAME);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(Microsoft.AspNetCore.Http.HttpContext context)
        {
            Microsoft.AspNetCore.Http.HttpRequest request = context.Request;
            if (directory == null
                || !(HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
                || !request.Path.StartsWithSegments(directoryPath)
                || request.Headers.ContainsKey(HeaderNames.Range))
            {
                await next(context);
                return;
            }

            string fileName = Path.GetFileName(request.Path.Value);
            if (string.IsNullOrEmpty(fileName) || fileName == "." || fileName == "..")
            {
                await next(context);
                return;
            }

            string filePath = Path.Combine(directory, fileName);
            if (!File.Exists(filePath))
            {
                await next(context);
                return;
            }

            string brotliPath = filePath + StaticResourcePublisher.EXTENSION_BROTLI;
            string gzipPath = filePath + StaticResourcePublisher.EXTENSION_GZIP;
            List<string> acceptEncodings = ParseAcceptEncodings(request.Headers[HeaderNames.AcceptEncoding]);

            string compression = null;
            string path = filePath;
            if (acceptEncodings.Contains("br", StringComparer.OrdinalIgnoreCase) && File.Exists(brotliPath))
            {
                path = brotliPath;
                compression = "br";
            }
            else if (acceptEncodings.Contains("gzip", StringComparer.OrdinalIgnoreCase) && File.Exists(gzipPath))
            {
                path = gzipPath;
                compression = "gzip";
            }

            FileInfo file = new FileInfo(path);
            string etag = string.Concat("\"", file.LastWriteTimeUtc.Ticks.ToString("x", CultureInfo.InvariantCulture),
                                        "-", file.Length.ToString("x", CultureInfo.InvariantCulture), "\"");
            Microsoft.AspNetCore.Http.HttpResponse response = context.Response;

            response.Headers[HeaderNames.CacheControl] = CACHE_CONTROL_VALUE;
            response.Headers[HeaderNames.ETag] = etag;
            response.Headers[HeaderNames.Vary] = HeaderNames.AcceptEncoding;

            if (IsNotModified(request, etag, file.LastWriteTimeUtc))
            {
                response.StatusCode = StatusCodes.Status304NotModified;
                return;
            }

            // 压缩文件的类型仍按原始扩展名（.js、.css）给出
            if (contentTypeProvider.TryGetContentType(fileName, out string contentType))
            {
                response.ContentType = contentType;
            }

            if (compression != null)
            {
                response.Headers[HeaderNames.ContentEncoding] = compression;
            }

            response.ContentLength = file.Length;
            if (HttpMethods.IsHead(request.Method))
            {
                return;
            }

            Logger.DebugFormat("Send static resource \"{0}\" ({1}).", fileName, compression ?? "identity");
            await response.SendFileAsync(path);
        }

        /// <summary>
        /// 解析 Accept-Encoding 中客户端可接受的编码（忽略 q=0 的项）
        /// </summary>
        /// <param name="acceptEncoding"></param>
        /// <returns></returns>
        private static List<string> ParseAcceptEncodings(string acceptEncoding)
        {
            List<string> encodings = new List<string>();
            if (string.IsNullOrEmpty(acceptEncoding))
            {
                return encodings;
            }

            foreach (string item in acceptEncoding.Split(','))
            {
                string[] parts = item.Trim().Split(';');
                string name = parts[0].Trim();
                if (name.Length == 0)
                {
                    continue;
                }

                bool acceptable = true;
                for (int i = 1; i < parts.Length; i++)
                {
                    string parameter = parts[i].Trim();
                    if (parameter.StartsWith("q=", StringComparison.OrdinalIgnoreCase)
                        && Double.TryParse(parameter.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out double quality)
                        && quality <= 0)
                    {
                        acceptable = false;
                        break;
                    }
                }

                if (acceptable)
                {
                    encodings.Add(name);
                }
            }

            return encodings;
        }

        /// <summary>
        /// 条件请求是否命中（命中则返回 304）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="etag"></param>
        /// <param name="lastModifiedUtc"></param>
        /// <returns></returns>
        private static bool IsNotModified(Microsoft.AspNetCore.Http.HttpRequest request, string etag, DateTime lastModifiedUtc)
        {
            string ifNoneMatch = request.Headers[HeaderNames.IfNoneMatch];
            if (!string.IsNullOrEmpty(ifNoneMatch))
            {
                foreach (string item in ifNoneMatch.Split(','))
                {
                    string value = item.Trim();
                    if (value == "*" || string.Equals(value, etag, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
                return false;
            }

            string ifModifiedSince = request.Headers[HeaderNames.IfModifiedSince];
            if (!string.IsNullOrEmpty(ifModifiedSince)
                && DateTime.TryParse(ifModifiedSince, CultureInfo.InvariantCulture,
                                     DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out DateTime since))
            {
                // HTTP 日期精度为秒，故把文件时间截断到秒再比较
                return lastModifiedUtc.AddTicks(-(lastModifiedUtc.Ticks % TimeSpan.TicksPerSecond)) <= since;
            }

            return false;
        }
    }
}

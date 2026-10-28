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

using Ea.FileStoring;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 文件传输器
    /// </summary>
    public sealed class FileTransfer
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string mimeType;
        private bool? isWebVideo;

        /// <summary>
        /// 缓冲区大小
        /// </summary>
        public int BufferSize
        {
            get;
            set;
        } = 4096;

        /// <summary>
        /// 强制让浏览器下载（通过设置HTTP MIME类型来实现）
        /// </summary>
        public bool ForceDownload
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string MimeType
        {
            get => mimeType;
            set
            {
                mimeType = value;
                isWebVideo = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private bool IsWebVideo
        {
            get => isWebVideo ??= MimeTypeMapping.IsWebVideo(MimeType);
        }

        /// <summary>
        /// 
        /// </summary>
        public string FilePath
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FileName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Etag
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private void Check()
        {
        }

        #region 异步传输

        /// <summary>
        /// 传输指定的文本内容
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="text"></param>
        public async Task TransferAsync(HttpContext httpContext, string text)
        {
            Check();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(text));
            await TransferAsync(httpContext, ms);
        }

        /// <summary>
        /// 传输指定的文本内容（异步）
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="bytes"></param>
        public async Task TransferAsync(HttpContext httpContext, byte[] bytes)
        {
            Check();
            MemoryStream ms = new MemoryStream(bytes);
            await TransferAsync(httpContext, ms);
        }

        /// <summary>
        /// 使用指定的动作异步传输内容
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="handler"></param>
        public async Task TransferAsync(HttpContext httpContext, Func<Stream, Task> handler)
        {
            HttpResponse response = httpContext.Response;
            SetResponse(httpContext.Request, response);
            await handler(response.AsyncBody);
        }

        /// <summary>
        /// 异步传输文件路径指定的内容
        /// </summary>
        public async Task TransferAsync(HttpContext httpContext)
        {
            using (Stream stream = File.OpenRead(FilePath))
            {
                await TransferAsync(httpContext, stream);
            }
        }

        /// <summary>
        /// 异步传输指定流中的所有的数据
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="stream"></param>
        public async Task TransferAsync(HttpContext httpContext, Stream stream)
        {
            HttpRequest request = httpContext.Request;
            HttpResponse response = httpContext.Response;

            SetResponse(request, response);

            long totalLength = stream.Length;
            long[] range = new long[2];
            if (GetRange(range, request.Headers["Range"], totalLength))
            {
                // 支持断点续传
                response.StatusCode = 206;
            }

            response.AppendHeader("Content-Range", String.Format("bytes {0}-{1}/{2}", range[0], range[1], totalLength));
            response.AppendHeader("Content-Length", (range[1] - range[0] + 1).ToString(CultureInfo.InvariantCulture));

            if (!string.IsNullOrEmpty(Etag))
            {
                response.SetETag(Etag);
            }

            int bufferSize = Math.Max(BufferSize, 1024);
            byte[] buffer = new byte[bufferSize];

            stream.Position = range[0];

            Logger.Start(String.Format("Transfer file(size={0})", totalLength));
            try
            {
                // 要传输的总字节数
                long remaining = range[1] - range[0] + 1;
                while (remaining > 0)
                {
                    int bytesToRead = (int)Math.Min(bufferSize, remaining);
                    int read = await stream.ReadAsync(buffer, 0, bytesToRead);

                    // 流提前结束
                    if (read == 0) break;

                    await response.AsyncBody.WriteAsync(buffer, 0, read);
                    remaining -= read;
                }
            }
            finally
            {
                Logger.Stop();
            }
        }

        #endregion

        /// <summary>
        /// 设置响应头等信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void SetResponse(HttpRequest request, HttpResponse response)
        {
            response.Clear();

            string contentDispositionPrefix;
            if (ForceDownload)
            {
                contentDispositionPrefix = "attachment";
                if (request.Support.XMsdownload)
                {
                    response.ContentType = "application/x-msdownload; charset=utf8";
                }
                else
                {
                    response.ContentType = MimeType + "; charset=utf8";
                }

                // 避免浏览器直接打开，特别是IE，常常自动识别后打开，而不是预先设定的下载动作
                response.AppendHeader("X-Download-Options", "noopen");
            }
            else
            {
                contentDispositionPrefix = "inline";
                response.ContentType = MimeType + "; charset=utf8";
            }

            if (string.IsNullOrEmpty(FileName))
            {
                response.AppendHeader("Content-Disposition", "inline");
            }
            else
            {
                // 使用 RFC 5987 标准格式
                // 格式：Content-Disposition: inline; filename="fallback_name"; filename*=UTF-8''<percent-encoded>
                // 注意：filename* 的值必须是 percent-encoded 的 UTF-8 文本（ext-value），且不能带引号；
                //       不能直接放原始文件名，只要其中含非 ASCII 字符，Kestrel 就会拒绝该响应头
                //       （Invalid non-ASCII or control character in header），导致整个响应失败、内容为空
                // Uri.EscapeDataString 会保留 !'()* 中的 '()*，而它们不属于 RFC 5987 的 attr-char，这里再收紧一次
                string encodedFileName = Uri.EscapeDataString(FileName)
                    .Replace("'", "%27")
                    .Replace("(", "%28")
                    .Replace(")", "%29")
                    .Replace("*", "%2A");

                // 浏览器优先使用 filename*，按 UTF-8 解码出真实文件名
                string dispositionHeader = $"{contentDispositionPrefix}; filename=\"{encodedFileName}\"; filename*=UTF-8''{encodedFileName}";
                response.AppendHeader("Content-Disposition", dispositionHeader);
            }
        }

        /// <summary>
        /// 获取断点续传的范围信息
        /// </summary>
        /// <param name="range"></param>
        /// <param name="text"></param>
        /// <param name="totalLength"></param>
        /// <returns></returns>
        private bool GetRange(long[] range, string text, long totalLength)
        {
            // 0长度文件不需要计算范围
            if (totalLength == 0L)
            {
                return false;
            }

            long endIndex = totalLength - 1;

            if (text != null && text.StartsWith("bytes="))
            {
                string[] rs = text.Substring(6).Split(',');
                if (rs.Length == 1)
                {
                    string[] r = rs[0].Split('-');
                    range[0] = (r[0].Length > 0 ? long.Parse(r[0]) : 0);

                    if (r[1].Length > 0)
                    {
                        range[1] = long.Parse(r[1]);
                    }
                    else
                    {
                        if (IsWebVideo)
                        {
                            // 视频首部分只传输1M，确保秒开
                            if (range[0] == 0L)
                            {
                                // 第一部分1M
                                range[1] = Math.Min(1024 * 1024, endIndex);
                            }
                            else
                            {
                                // 后续每次2-4M
                                range[1] = Math.Min(range[0] + 4 * 1024 * 1024, endIndex);
                            }
                        }
                        else
                        {
                            // 其它文件每次5-10M
                            range[1] = Math.Min(range[0] + 5 * 1024 * 1024, endIndex); ;
                        }
                    }
                    return true;
                }
            }

            // 不支持断点续传
            range[0] = 0;
            range[1] = endIndex;
            return false;
        }
    }
}
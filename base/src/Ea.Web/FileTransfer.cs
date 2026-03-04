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
            get;
            set;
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
            response.AppendHeader("Content-Length", (range[1] - range[0]).ToString(CultureInfo.InvariantCulture));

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
                string encodedFileName = request.Support.DownloadFileNameEscapable ? Uri.EscapeDataString(FileName) : FileName;
                if (request.Support.FileNameNeedEncodingPrefix)
                {
                    response.AppendHeader("Content-Disposition", $"{contentDispositionPrefix}; filename*=UTF-8''\"{encodedFileName}\"");
                }
                else
                {
                    response.AppendHeader("Content-Disposition", $"{contentDispositionPrefix}; filename=\"{encodedFileName}\"");
                }
            }
        }

        /// <summary>
        /// 获取断点续传的范围信息
        /// </summary>
        /// <param name="range"></param>
        /// <param name="text"></param>
        /// <param name="totalLength"></param>
        /// <returns></returns>
        private static bool GetRange(long[] range, string text, long totalLength)
        {
            // 0长度文件不需要计算范围
            if (totalLength == 0L)
            {
                return false;
            }

            if (text != null && text.StartsWith("bytes="))
            {
                string[] rs = text.Substring(6).Split(',');
                if (rs.Length == 1)
                {
                    string[] r = rs[0].Split('-');
                    range[0] = (r[0].Length > 0 ? long.Parse(r[0]) : 0);
                    range[1] = (r[1].Length > 0 ? long.Parse(r[1]) : totalLength);
                    return true;
                }
            }

            // 不支持断点续传
            range[0] = 0;
            range[1] = totalLength;
            return false;
        }
    }
}
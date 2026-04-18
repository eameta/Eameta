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

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Buffers;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HttpResponse
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly ArrayPool<byte> ArrayPool = ArrayPool<byte>.Shared;

        private readonly Microsoft.AspNetCore.Http.HttpResponse raw;
        private readonly FileBufferingWriteCaptureStream body;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="raw"></param>
        /// <param name="traceId"></param>
        internal HttpResponse(Microsoft.AspNetCore.Http.HttpResponse raw, Comb traceId)
        {
            this.raw = raw;
            TraceId = traceId;
            body = new FileBufferingWriteCaptureStream(new FileBufferingWriteStream(memoryThreshold: 64 * 1024, bufferLimit: 20 * 1024 * 1024));
        }

        /// <summary>
        /// Trace标识
        /// </summary>
        public Comb TraceId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        public void Write(string s)
        {
            if (String.IsNullOrEmpty(s))
            {
                return;
            }

            var byteCount = Encoding.UTF8.GetByteCount(s);
            byte[] buffer = ArrayPool.Rent(byteCount);

            try
            {
                int encodedCount = Encoding.UTF8.GetBytes(s, 0, s.Length, buffer, 0);
                body.Write(buffer, 0, encodedCount);
            }
            finally
            {
                ArrayPool.Return(buffer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        public void Write(byte[] buffer)
        {
            body.Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType
        {
            get { return raw.ContentType; }
            set { raw.ContentType = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Stream Body
        {
            get { return body; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Stream AsyncBody
        {
            get => raw.Body;
        }

        /// <summary>
        /// 将缓冲区内容写入原始响应流
        /// </summary>
        public async ValueTask CopyToResponseAsync()
        {
            if (Body.Length == 0) return;

            await body.DrainBufferAsync(raw.Body);
            await raw.Body.FlushAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetCapturedText()
        {
            return body.GetCapturedText();
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            // 这里调用清理会导致HttpHeaders的设置丢失
            // TODO: 考虑之后将HttpHeaders彻底隔离，避免在这里直接调用raw
            // 这里清理会导致Cookie设置失效
            // raw.Clear();
            if (raw.Body.CanSeek)
            {
                raw.Body.SetLength(0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int StatusCode
        {
            get { return raw.StatusCode; }
            set { raw.StatusCode = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string StatusDescription
        {
            get { return null; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public IHeaderDictionary Headers
        {
            get { return raw.Headers; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void AppendHeader(string name, string value)
        {
            raw.Headers.Append(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        internal Microsoft.AspNetCore.Http.HttpResponse Raw
        {
            get => raw;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Flush()
        {
            body.Flush();
        }

        #region Cookie

        /// <summary>
        /// 
        /// </summary>
        public IResponseCookies Cookies
        {
            get => raw.Cookies;
        }

        #endregion

        #region 缓存

        /// <summary>
        /// 启用缓存
        /// </summary>
        /// <param name="enableExpires">启用有效期（可以减少请求数）</param>
        public void EnableCache(bool enableExpires)
        {
            if (enableExpires)
            {
                raw.Headers.AppendCommaSeparatedValues("Cache-Control", "private", "max-age=31536000");
            }
        }

        /// <summary>
        /// 禁用缓存
        /// </summary>
        public void DisableCache()
        {
            raw.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            // HTTP/1.0 兼容
            raw.Headers["Pragma"] = "no-cache"; 
            raw.Headers["Expires"] = "0";
        }

        /// <summary>
        /// 设置ETAG标签
        /// </summary>
        /// <param name="etag"></param>
        public void SetETag(string etag)
        {
            raw.Headers["ETag"] = etag;
        }

        #endregion
    }
}

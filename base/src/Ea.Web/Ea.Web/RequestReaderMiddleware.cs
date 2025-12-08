using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.ObjectPool;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public class RequestReaderMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ObjectPool<MemoryStream> memoryStreamPool;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="next"></param>
        /// <param name="memoryStreamPool"></param>
        public RequestReaderMiddleware(RequestDelegate next, ObjectPool<MemoryStream> memoryStreamPool)
        {
            this.next = next;
            this.memoryStreamPool = memoryStreamPool; // 通过依赖注入获取池实例
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public virtual async Task Invoke(Microsoft.AspNetCore.Http.HttpContext context)
        {
            // 从池中借出 MemoryStream，而不是 new
            var requestBodyStream = memoryStreamPool.Get();
            var originalRequestBody = context.Request.Body;

            try
            {
                // 重置流状态，确保每次使用都是干净的
                requestBodyStream.SetLength(0);
                requestBodyStream.Seek(0, SeekOrigin.Begin);

                // 将请求体复制到借出的 MemoryStream
                await context.Request.Body.CopyToAsync(requestBodyStream);
                requestBodyStream.Seek(0, SeekOrigin.Begin);

                var requestBodyData = requestBodyStream.ToArray();
                context.Items[HttpRequest.BODY_KEY] = requestBodyData;
                requestBodyStream.Seek(0, SeekOrigin.Begin);
                context.Request.Body = new MemoryStream(requestBodyData);

                await next(context);
            }
            finally
            {
                // 确保归还流，这是对象池使用的关键！
                memoryStreamPool.Return(requestBodyStream);
                // 恢复原始请求体
                context.Request.Body = originalRequestBody;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class MemoryStreamPoolPolicy : IPooledObjectPolicy<MemoryStream>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public MemoryStream Create()
            {
                // 创建新的 MemoryStream 实例
                return new MemoryStream();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="stream"></param>
            /// <returns></returns>
            public bool Return(MemoryStream stream)
            {
                // 关键：检查流是否为 null 以及是否仍可写入
                if (stream == null || !stream.CanWrite)
                {
                    // 如果流不可用，返回 false 表示不应放回池中。
                    // 对象池可能会销毁该对象。
                    return false;
                }

                try
                {
                    // 安全地重置流状态
                    stream.SetLength(0);
                    stream.Seek(0, SeekOrigin.Begin);
                    return true; // 重置成功，可放回池中复用
                }
                catch (ObjectDisposedException)
                {
                    // 流已被 Dispose，肯定不可再用了
                    return false;
                }
                catch (NotSupportedException)
                {
                    // 处理其他意外情况，例如流已关闭
                    return false;
                }
            }
        }
    }
}

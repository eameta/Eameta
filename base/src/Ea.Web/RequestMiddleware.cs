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
using Microsoft.Extensions.ObjectPool;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 记录请求内容的中间件
/// </summary>
public class RequestMiddleware
{
    private readonly RequestDelegate next;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="next"></param>
    public RequestMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task InvokeAsync(Microsoft.AspNetCore.Http.HttpContext context)
    {
        var originalRequestBody = context.Request.Body;

        // 只处理可 Seek 或启用 buffering 的请求
        if (!originalRequestBody.CanSeek || context.Request.ContentLength == null || context.Request.ContentLength == null)
        {
            await next(context);
            return;
        }

        string bodyText = null;
        const int maxLogSize = 10 * 1024; // 最多记录 10KB

        try
        {
            // 重置位置（因为可能被前面的中间件读过）
            originalRequestBody.Seek(0, SeekOrigin.Begin);

            using var reader = new StreamReader(originalRequestBody, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
            var buffer = new char[maxLogSize];
            int read = await reader.ReadAsync(buffer, 0, buffer.Length);
            bodyText = new string(buffer, 0, read);

            // 如果超过 maxLogSize，说明还有更多内容
            if (read > maxLogSize)
            {
                bodyText = new string(buffer, 0, maxLogSize) + "... [truncated]";
            }
            else
            {
                bodyText = new string(buffer, 0, read);
            }
        }
        catch (Exception ex)
        {
            // 记录读取失败，但不要中断请求
            bodyText = $"[Failed to read body: {ex.Message}]";
        }
        finally
        {
            // 恢复流位置供后续使用
            originalRequestBody.Seek(0, SeekOrigin.Begin);
        }

        // 存入 Items 供日志中间件或 ActionFilter 使用
        context.Items[HttpRequest.BODY_KEY] = bodyText;

        await next(context);
    }
}

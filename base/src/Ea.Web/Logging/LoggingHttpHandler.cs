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

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web.Logging;

/// <summary>
/// 
/// </summary>
public class LoggingHttpHandler : DelegatingHandler
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly ILogger<LoggingHttpHandler> _logger;
    private readonly IHostEnvironment _env;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="env"></param>
    public LoggingHttpHandler(ILogger<LoggingHttpHandler> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var requestId = Guid.NewGuid().ToString("N")[..8];

        // 基础日志（安全）
        if (Logger.IsDebugEnabled)
        {
            Logger.Debug($"HTTP Request {requestId} {request.Method} {request.RequestUri}");
        }
        /*
        _logger.LogInformation(
            "HTTP Request {RequestId} {Method} {Uri}",
            requestId, request.Method, request.RequestUri);*/

        // 开发环境才记录 Body
        //if (_env.IsDevelopment() && _logger.IsEnabled(LogLevel.Information))
        //{
            await LogRequestAsync(request, requestId, cancellationToken);
        //}

        var response = await base.SendAsync(request, cancellationToken);

        // 非成功响应一定记录
        //if (!response.IsSuccessStatusCode)
        //{
            await LogResponseAsync(response, requestId, cancellationToken);
        //}

        return response;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="requestId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private async Task LogRequestAsync(HttpRequestMessage request, string requestId, CancellationToken cancellationToken)
    {
        if (request.Content == null)
            return;

        if (Logger.IsDebugEnabled)
        {
            var body = await SafeReadContent(request.Content, cancellationToken);
            Logger.Debug($"HTTP Request Body {requestId}: {Truncate(body)}");
        }
        /*
        _logger.LogInformation(
            "HTTP Request Body {RequestId}: {Body}",
            requestId, Truncate(body));*/
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="response"></param>
    /// <param name="requestId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private async Task LogResponseAsync(HttpResponseMessage response, string requestId, CancellationToken cancellationToken)
    {
        if (Logger.IsDebugEnabled)
        {
            var body = await SafeReadContent(response.Content, cancellationToken);
            Logger.Debug($"HTTP Error {requestId} {(int)response.StatusCode} {response.ReasonPhrase}: {Truncate(body)}");
        }
        /*
        _logger.LogWarning(
            "HTTP Error {RequestId} {(int)StatusCode} {ReasonPhrase}: {Body}",
            requestId, (int)response.StatusCode, response.ReasonPhrase,
            Truncate(body));*/
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="content"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private static async Task<string> SafeReadContent(HttpContent content, CancellationToken cancellationToken)
    {
        try
        {
            return await content.ReadAsStringAsync(cancellationToken);
        }
        catch
        {
            return "<unreadable content>";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <param name="max"></param>
    /// <returns></returns>
    private static string Truncate(string value, int max = 40000)
        => string.IsNullOrEmpty(value)
            ? ""
            : value.Length <= max
                ? value
                : value[..max] + "...(truncated)";
}
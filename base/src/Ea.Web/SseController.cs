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

using Ea.Authorization;
using Ea.Data.Inner;
using Ea.Diagnostics;
using Ea.Text;
using Ea.Web.Authentication;
using Ea.Web.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// SSE（Server-Sent Events）专用的Controller
/// </summary>
[ApiController]
[Route("sse")]
public class SseController: ControllerBase
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 
    /// </summary>
    private async Task PreprocessHttpContextAndAuthenticate()
    {
        KernelStatus kernelStatus = KernelStatus.Normal;
        RequestConfiguration requestConfiguration;
        HttpContext httpContext;
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(HttpContext)))
        {
            Comb traceId = TraceIdManager.Instance.Next();
            Kernel kernel = runningContext.Kernel;
            kernelStatus = kernel.Status;

            // 内核发生致命异常时，避免执行可配置页面，转到专门的错误处理页面
            if (kernelStatus == KernelStatus.Fatal)
            {
                throw new UnauthorizedException("平台错误，暂停执行");
            }

            requestConfiguration = RequestConfiguration.GetCurrent(kernel);
            IFormCollection rawForms = null;
            if (HttpContext.Request.HasFormContentType)
            {
                rawForms = await HttpContext.Request.ReadFormAsync();
            }
            httpContext = new HttpContext(runningContext, HttpContext, rawForms, traceId);
            Web.HttpContext.SetCurrent(httpContext);
        }

        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(RequestAuthenticator.Authenticate)))
        {
            Principal principal = new RequestAuthenticator(httpContext).Authenticate(runningContext);
            httpContext.User = principal;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="idString"></param>
    /// <param name="lastUpdated"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("scalar/{idString}")]
    public async Task GetScalar(string idString, [FromQuery] string lastUpdated, CancellationToken cancellationToken)
    {
        // 设置响应头
        Response.Headers.Add("Content-Type", "text/event-stream");
        Response.Headers.Add("Cache-Control", "no-cache");
        Response.Headers.Add("Connection", "keep-alive");

        Comb id = Comb.Parse(idString);

        PreprocessHttpContextAndAuthenticate();

        var writer = new StreamWriter(Response.Body, EncodingWithoutBom.Utf8, leaveOpen: true);
        object valueCache = null;

        // 解析 lastUpdated
        DateTime lastUpdateTime = string.IsNullOrEmpty(lastUpdated)
            ? DateTime.MinValue
            : DateTime.Parse(lastUpdated, null, System.Globalization.DateTimeStyles.RoundtripKind);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                // 查询标量，有变化则返回值，无变化返回空
                using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(GetScalar)))
                {
                    BentityScalar bentityScalar = runningContext.Service<IBentityScalarService>().Get(id);
                    object value = runningContext.Plain.Serialize(bentityScalar.Inquire(runningContext));
                    if (value != valueCache)
                    {
                        await writer.WriteAsync($"data: {runningContext.Plain.Serialize(valueCache = value)}\n\n");
                        await writer.FlushAsync();
                    }
                }

                // 每 3 秒轮询一次（也可用信号量/Channel 实现推送）
                await Task.Delay(3000, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break; // 客户端断开
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                Logger.Warn($"获取标量{id}时发生错误", ex);

                // 等待一段时间后重试，避免高频失败
                await Task.Delay(8000, cancellationToken);
            }
        }

        await writer.DisposeAsync();
    }
}

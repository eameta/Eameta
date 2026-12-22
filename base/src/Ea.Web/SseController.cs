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
    private async Task<Principal> PreprocessHttpContextAndAuthenticate()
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

            return principal;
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

        // 必须等待认证完成，否则后面的取值可能在未认证（或认证失败）的情况下进行
        Principal principal;
        try
        {
            principal = await PreprocessHttpContextAndAuthenticate();
        }
        catch (Exception ex)
        {
            Logger.Warn($"订阅标量{id}时认证失败", ex);
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        // lastUpdated 目前只是预留：要等变更侦听与标量缓存实现后，才有"上次更新时间"可比对
        var writer = new StreamWriter(Response.Body, EncodingWithoutBom.Utf8, leaveOpen: true);
        string valueCache = null;

        // 兜底：一直等不到变化通知时，最多隔这么久也重算一次，兼作连接保活
        TimeSpan timeout = TimeSpan.FromSeconds(30);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                // 长连接不会重新走请求认证：每轮重新取一次用户角色，避免组织调整后继续使用旧快照。
                if (principal.Identity != null && principal.Identity.IsAuthenticated)
                {
                    try
                    {
                        using (IRunningContext refreshContext = Kernel.CreateRunningContext(nameof(GetScalar)))
                        {
                            Principal refreshed = PrincipalUtil.Create(refreshContext, principal.Identity);
                            principal = refreshed;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn("刷新SSE用户角色失败，继续使用旧身份", ex);
                    }
                }

                // 认证是在另一个异步方法里做的，当前用户（AsyncLocal）不会自动带到这里，每轮显式设一次
                Principal.SetCurrent(principal);

                long knownVersion;

                // 查询标量，有变化则返回值，无变化返回空
                using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(GetScalar)))
                {
                    BentityScalar bentityScalar = runningContext.Service<IBentityScalarService>().Get(id);
                    knownVersion = BentityScalarCacheService.Instance.GetVersion(id);

                    // 用户型按登录人分别缓存；没登录的不缓存，每次重算
                    DataKey? userKey = null;
                    bool cacheable = true;
                    if (bentityScalar.IsUser)
                    {
                        if (principal.Identity.IsAuthenticated)
                        {
                            userKey = principal.Identity.UserKey;
                        }
                        else
                        {
                            cacheable = false;
                        }
                    }

                    // 注意：valueCache 必须是 string 类型，否则 != 走引用比较，"值没变就不推送"会失效
                    string value;
                    if (!cacheable || !BentityScalarCacheService.Instance.TryGet(id, userKey, out value))
                    {
                        value = runningContext.Plain.Serialize(bentityScalar.Inquire(runningContext));
                        if (cacheable)
                        {
                            BentityScalarCacheService.Instance.Set(id, userKey, value);
                        }
                    }

                    if (value != valueCache)
                    {
                        await writer.WriteAsync($"data: {value}\n\n");
                        await writer.FlushAsync();
                        valueCache = value;
                    }
                }

                // 等数据变化的通知；超时也重算一次，同时给连接保活
                if (!await BentityScalarCacheService.Instance.WaitForChangeAsync(id, knownVersion, timeout, cancellationToken))
                {
                    await writer.WriteAsync(": keep-alive\n\n");
                    await writer.FlushAsync();
                }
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

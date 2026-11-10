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

using Ea.Authentication.Sso;
using Ea.Authorization;
using Ea.Diagnostics;
using Ea.Extensive;
using Ea.Logging;
using Ea.Net;
using Ea.Scheduling;
using Ea.Web.Authentication;
using Ea.Web.Authentication.Sso;
using Ea.Web.Configuration;
using Ea.Web.Logging;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.Static;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.ObjectPool;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
public class Startup
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="configuration"></param>
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    /// <summary>
    /// 
    /// </summary>
    public IConfiguration Configuration { get; }

    /// <summary>
    /// This method gets called by the runtime. Use this method to add services to the container.
    /// </summary>
    /// <param name="services"></param>
    public void ConfigureServices(IServiceCollection services)
    {
        // 压缩选项
        services.Configure<BrotliCompressionProviderOptions>(options =>
            {
                options.Level = CompressionLevel.Optimal;
            })
            .Configure<GzipCompressionProviderOptions>(options =>
            {
                options.Level = CompressionLevel.Optimal;
            })
            .AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
                options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
                {
                    "application/atom+xml",
                    "application/javascript",
                    "application/json",
                    "application/xml",
                    "application/xhtml+xml",

                    "image/svg+xml",

                    "text/css",
                    "text/javascript",
                    "text/json",
                    "text/html",
                    "text/html; charset=utf-8",
                    "text/plain",
                    "text/xml"
                });
            });

        services.Configure<FormOptions>(x =>
        {
            x.MultipartHeadersLengthLimit = Int32.MaxValue;
            x.MultipartBoundaryLengthLimit = Int32.MaxValue;
            x.MultipartBodyLengthLimit = Int64.MaxValue;
            x.ValueLengthLimit = Int32.MaxValue;
            x.BufferBodyLengthLimit = Int64.MaxValue;
            x.MemoryBufferThreshold = Int32.MaxValue;
            x.KeyLengthLimit = Int32.MaxValue;
            x.ValueLengthLimit = Int32.MaxValue;
        });

        services.AddTransient<LoggingHttpHandler>();

        services.AddHttpClient(Kernel.ProductKey)
            .AddHttpMessageHandler<LoggingHttpHandler>();

        services.AddScoped<IUrlCheckHelper, UrlCheckHelper>();

        services.AddControllers();

        // PostgreSql的兼容性设置
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        // OpenGauss的兼容性设置
        AppContext.SetSwitch("OpenGauss.NET.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("OpenGauss.NET.DisableDateTimeInfinityConversions", true);
    }

    /// <summary>
    /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    /// </summary>
    /// <param name="app"></param>
    /// <param name="env"></param>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        env.ContentRootPath = Util.GetKernelAssemblyDirectory();

        app
            // 启用请求缓冲
            .Use((ctx, next) =>
            {
                ctx.Request.EnableBuffering();
                return next();
            })
            // 开始到结束（处理初始化和清理）
            .UseMiddleware<BeginEndMiddleware>()
            // 验证Host
            .UseMiddleware<HostValidationMiddleware>()
            // 
            .UseMiddleware<CspMiddleware>()
            // 记录请求信息
            .UseMiddleware<RequestMiddleware>();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            // 忽略客户端断开连接异常，避免日志刷屏
            app.UseExceptionHandler(appBuilder =>
            {
                appBuilder.Run(async context =>
                {
                    var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>()?.Error;
                    if (ex is Microsoft.AspNetCore.Connections.ConnectionResetException)
                    {
                        context.Response.StatusCode = 200;
                        return;
                    }

                    // 其他异常：什么都不做，让系统自己处理，不跳转到不存在的页面
                    context.Response.StatusCode = 500;
                    await Task.CompletedTask;
                });
            });
        }

        var contentTypeProvider = new FileExtensionContentTypeProvider();
        // pdf.js的文件类型
        contentTypeProvider.Mappings[".mjs"] = "application/javascript";
        contentTypeProvider.Mappings[".ftl"] = "application/javascript";
        contentTypeProvider.Mappings[".json"] = "application/json";

        string webRootDirectory = Path.Combine(env.ContentRootPath, "wwwroot");

        // 平台生成型静态资源（合并样式、脚本）写到 wwwroot/ea 下，目录与下面的 FileProvider 保持同源
        StaticResourcePublisher.RootDirectory = webRootDirectory;

        // 平台生成的静态资源由引擎返回，才能按 Accept-Encoding 下发预压缩文件（.br/.gz）。
        // 注意：IIS 上需要让 /ea 路径走 aspNetCore 处理程序（见站点 web.config），否则 IIS 会先返回未压缩的原文件。
        app.UseMiddleware<StaticResourceMiddleware>(webRootDirectory, contentTypeProvider);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(webRootDirectory),
            RequestPath = "",
            ContentTypeProvider = contentTypeProvider,
            OnPrepareResponse = PrepareStaticFileResponse
        });

        // 启用压缩
        app.UseResponseCompression();

        // 路径重写
        var rewriteOptions = new RewriteOptions();
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(UrlRewriting)))
        {
            UrlRewriting urlRewriting = UrlRewriting.GetFromFile(runningContext.Kernel);
            foreach (UrlRewritingItem urlRewritingItem in urlRewriting.Items)
            {
                rewriteOptions.AddRewrite(urlRewritingItem.Regex, urlRewritingItem.Replace, true);
            }
            UrlRewritingInfo.SetRunning(urlRewriting);
            // 记录已加载插件的Hash值，不一致时提醒重启进程
            Program.AddinsHash = runningContext.Kernel.Addin.Hash;
        }
        app.UseRewriter(rewriteOptions);

        // 在UseRewriter之后
        app.UseRouting();

        // 插件（如设计器）里的 MVC 控制器也要能被 MapControllers 发现：插件程序集在运行时从
        // addins 目录加载，不属于入口程序集的静态引用，必须显式登记为 ApplicationPart。
        RegisterAddinApplicationParts(app);

        app.UseWebSockets();
        app.UseEndpoints(endpoints =>
        {
            ResponderMoldManager moldManager;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ResponderMoldManager)))
            {
                moldManager = ResponderMold.GetManager(runningContext.Kernel);
            }

            foreach(ResponderMold mold in moldManager.GetAll())
            {
                RequestDoing requestDoing = new(app, env, mold);
                if (mold.IsMultiple)
                {
                    endpoints.MapGet(mold.Path + "!{rid:guid}", requestDoing.DoRequest);
                    endpoints.MapPost(mold.Path + "!{rid:guid}", requestDoing.DoRequest);
                }
                else
                {
                    endpoints.MapGet(mold.Path, requestDoing.DoRequest);
                    endpoints.MapPost(mold.Path, requestDoing.DoRequest);
                }
            }

            endpoints.MapControllers();
        });
    }

    /// <summary>
    /// 平台自动生成的静态资源（<c>/ea/</c> 前缀，文件名含内容 Hash，内容不可变）设置长缓存，
    /// 其余静态文件的响应头保持原样。
    /// </summary>
    /// <param name="context"></param>
    private static void PrepareStaticFileResponse(StaticFileResponseContext context)
    {
        if (context.Context.Request.Path.StartsWithSegments("/" + StaticResourcePublisher.DIRECTORY_NAME))
        {
            context.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
        }
    }

    /// <summary>
    /// 把插件中带有 MVC 控制器的程序集登记为 MVC 的 ApplicationPart，使插件端点（如设计器的
    /// <c>/designmcp</c>）能被 <c>MapControllers</c> 路由到。
    /// <para>
    /// 只登记确实含有 <see cref="ControllerBase"/> 派生类型的程序集，避免把无关插件纳入 MVC 扫描；
    /// 反射失败（程序集无法完整加载）或取不到 <see cref="ApplicationPartManager"/> 时只记日志，不打断启动。
    /// </para>
    /// </summary>
    /// <param name="app">应用构建器。</param>
    private static void RegisterAddinApplicationParts(IApplicationBuilder app)
    {
        ApplicationPartManager partManager;
        try
        {
            partManager = app.ApplicationServices.GetService<ApplicationPartManager>();
        }
        catch (Exception ex)
        {
            Logger.Error("Resolve ApplicationPartManager error.", ex);
            return;
        }

        if (partManager == null)
        {
            return;
        }

        try
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(RegisterAddinApplicationParts)))
            {
                foreach (Addin addin in runningContext.Kernel.Addin.Addins)
                {
                    Assembly assembly = addin.Assembly;
                    if (assembly == null)
                    {
                        continue;
                    }

                    if (partManager.ApplicationParts.OfType<AssemblyPart>().Any(part => part.Assembly == assembly))
                    {
                        continue;
                    }

                    if (!ContainsController(assembly))
                    {
                        continue;
                    }

                    partManager.ApplicationParts.Add(new AssemblyPart(assembly));
                    Logger.Info($"Register MVC application part from addin \"{addin.Title}\" ({assembly.GetName().Name}).");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error("Register addin application parts error.", ex);
        }
    }

    /// <summary>
    /// 判断程序集里是否存在可用的 MVC 控制器类型。
    /// </summary>
    /// <param name="assembly">程序集。</param>
    /// <returns>存在返回 true。</returns>
    private static bool ContainsController(Assembly assembly)
    {
        try
        {
            return ContainsController(assembly.GetTypes());
        }
        catch (ReflectionTypeLoadException ex)
        {
            // 部分类型加载失败时仍按已成功加载的类型判断。
            Logger.Warn($"Load types of assembly \"{assembly.GetName().Name}\" partially failed.", ex);
            return ContainsController(ex.Types);
        }
        catch (Exception ex)
        {
            Logger.Warn($"Inspect assembly \"{assembly.GetName().Name}\" error.", ex);
            return false;
        }
    }

    /// <summary>
    /// 判断给定类型集合里是否存在可用的 MVC 控制器类型（跳过 null 与抽象类型）。
    /// </summary>
    /// <param name="types">类型集合。</param>
    /// <returns>存在返回 true。</returns>
    private static bool ContainsController(IEnumerable<Type> types)
    {
        foreach (Type type in types)
        {
            if (type != null && !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 请求处理器
    /// </summary>
    private sealed class RequestDoing
    {
        readonly IApplicationBuilder app;
        readonly IWebHostEnvironment env;
        private readonly ResponderMold _mold;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="mold"></param>
        public RequestDoing(IApplicationBuilder app, IWebHostEnvironment env, ResponderMold mold)
        {
            this.app = app;
            this.env = env;
            this._mold = mold;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rawHttpContext"></param>
        public async Task DoRequest(Microsoft.AspNetCore.Http.HttpContext rawHttpContext)
        {
            Comb traceId = TraceIdManager.Instance.Next();
            // 默认为ch-ZN
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(2052);

            HttpContextUtil.ParseIp(rawHttpContext.Request, out IPAddress ipAddress, out bool isLocal);
            LogContext.Current.TraceStart = DateTimeUtil.PreciseNow();
            LogContext.Current.TraceId = traceId;
            LogContext.Current.SpanId = SpanIdManager.Instance.Next();
            LogContext.Current.IpAddress = ipAddress;
            LogContext.Current.IsLogRequest = true;

            ResponderMold mold = _mold;

            if (mold.IsLogging)
            {
                LogContext.SetIsDebugIgnore(true);
                LogContext.SetIsInfoIgnore(true);
                LogContext.Current.IsLogRequest = false;
                LogContext.SetIsUnderLogging(true);
            }

            bool start = false;
            if (LogContext.IsPerformanceEnabled)
            {
                start = true;
                Logger.Start($"DoRequest {rawHttpContext.Request.Method} {rawHttpContext.Request.Path}", "Startup", "Startup DoRequest");
            }

            // 确保启动任务调度器服务（服务可能被中途停止，所以每次请求都确保任务调度器服务已启动）
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ISchedulerService)))
            {
                // 传入HttpClientFactory单例
                runningContext.Kernel.HttpClientFactory = app.ApplicationServices.GetRequiredService<IHttpClientFactory>();

                // 平台不正常时不在这里启动任务调度器服务
                if (runningContext.Kernel.Status == KernelStatus.Normal)
                {
                    try
                    {
                        runningContext.Service<ISchedulerService>();
                    }
                    catch (Service.ServiceException ex)
                    {
                        Logger.Error("启动\"时间任务服务\"发生异常", ex);
                        // 这里仅记录日志，忽略异常，是为了确保页面能正常响应
                    }
                }
            }

            KernelStatus kernelStatus = KernelStatus.Normal;
            KernelErrorType kernelErrorType = KernelErrorType.None;
            bool kernelDebug = false;
            bool isDiagnosticians = false;
            RequestConfiguration requestConfiguration = null;

            string responseBody = null;
            try
            {
                if (string.IsNullOrEmpty(rawHttpContext.Request.Path))
                {
                    // 虚拟目录时，强制不带/的访问重定向为带上/的访问
                    rawHttpContext.Response.Redirect(rawHttpContext.Request.PathBase + "/");
                    await rawHttpContext.Response.CompleteAsync();
                    return;
                }

                HttpContext httpContext;
                using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(HttpContext)))
                {
                    Kernel kernel = runningContext.Kernel;
                    requestConfiguration = RequestConfiguration.GetCurrent(runningContext.Kernel);
                    IFormCollection rawForms = null;
                    if (rawHttpContext.Request.HasFormContentType)
                    {
                        rawForms = await rawHttpContext.Request.ReadFormAsync(rawHttpContext.RequestAborted);
                    }
                    httpContext = new HttpContext(runningContext, rawHttpContext, rawForms, traceId);
                    HttpContext.SetCurrent(httpContext);

                    // 特殊处理首页的情况
                    if (mold.IsDefault)
                    {
                        if (httpContext.Request.Support.IsMobile && ResponderMold.GetManager(kernel).TryGet(typeof(DefaultMobile), out ResponderMold defaultMobile))
                        {
                            if (defaultMobile.GetResponders(runningContext).First().GetExtension<DefaultMobileResponderExtension>(runningContext).Enable)
                            {
                                mold = defaultMobile;
                            }
                        }
                    }

                    kernelDebug = kernel.Properties.ConfigurationSection.Debug;
                    kernelStatus = kernel.Status;
                    kernelErrorType = kernel.ErrorType;

                    // 内核发生致命异常时，避免执行可配置页面，转到专门的错误处理页面
                    if (kernelStatus == KernelStatus.Fatal)
                    {
                        if (mold.Configurable)
                        {
                            // 先处理身份认证，因为错误处理页面为确保安全也需要身份认证
                            Principal principal = new RequestAuthenticator(httpContext).Authenticate(runningContext);
                            // 执行由响应者模版提供的权限认证
                            mold.CheckInternal(runningContext, principal, false);
                            httpContext.User = principal;
                            isDiagnosticians = principal.IsInRole(SystemRoles.Diagnosticians);
                            // 呈现致命异常的处理页面内容
                            StartupUtil.RenderFatalException(runningContext, httpContext, mold, kernelDebug || isDiagnosticians, kernelErrorType);
                            await httpContext.Response.CopyToResponseAsync();
                            return;
                        }
                    }
                }

                try
                {
                    using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(RequestAuthenticator.Authenticate)))
                    {
                        Principal principal = new RequestAuthenticator(httpContext).Authenticate(runningContext);
                        // 执行由响应者模版提供的权限认证
                        mold.CheckInternal(runningContext, principal, false);
                        httpContext.User = principal;
                        isDiagnosticians = principal.IsInRole(SystemRoles.Diagnosticians);
                    }

                    Responder responder;
                    string dataIslandParmName;
                    using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(Responder)))
                    {
                        if (mold.IsMultiple)
                        {
                            string ridString = rawHttpContext.Request.Path;
                            ridString = ridString.Substring(ridString.IndexOf('!') + 1);
                            Comb responderId = Plain.DeserializeComb(ridString);
                            responder = mold.InternalGetResponder(runningContext, responderId);
                        }
                        else 
                        {
                            responder = CUtil.First(mold.GetResponders(runningContext));
                        }

                        // 单点登录（当页面必须身份认证且当前没有身份认证时）
                        if (httpContext.User.Identity.Id.IsEmpty && responder.GetCanInvokeSso(runningContext))
                        {
                            if (SsoConnectionSettings.TryGetCurrent(runningContext, out SsoConnectionSettings ssoConnectionSettings) && ssoConnectionSettings.Available)
                            {
                                httpContext.Redirect(runningContext.Kernel, CheckOrLogin.BuildUrl(runningContext, httpContext.Request));
                                return;
                            }
                        }

                        responder.Check(runningContext, false);
                        dataIslandParmName = WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName;
                        Logger.Context.SetResponder(responder.Mold.Id, responder.Id);
                    }

                    // 获取数据岛标识
                    Comb dataIslandId;
                    if (!httpContext.Request.Query.TryGet(dataIslandParmName, out dataIslandId))
                    {
                        httpContext.Request.Form.TryGet(dataIslandParmName, out dataIslandId);
                    }

                    // 提供默认值
                    rawHttpContext.Response.ContentType = "text/html; charset=utf-8";

                    using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(IHttpHandler)))
                    {
                        ResponderExtension responderExtension = responder.GetExtension(runningContext);
                        if (responderExtension.GetEnableDataIsland() || !dataIslandId.IsEmpty)
                        {
                            if (dataIslandId == Comb.Empty)
                            {
                                runningContext.CreateDataIsland();
                            }
                            else
                            {
                                runningContext.BindDataIsland(dataIslandId);
                            }
                        }
                        IHttpHandler httpHandler = responder.CreateHandler(runningContext, httpContext.CspNonce);
                        if (httpHandler is IAsyncHttpHandler asyncHttpHandler)
                        {
                            await asyncHttpHandler.ProcessRequestAsync(runningContext, httpContext);
                        }
                        else
                        {
                            httpHandler.ProcessRequest(runningContext, httpContext);
                        }
                    }
                }
                catch (UnauthorizedException ex)
                {
                    // 权限问题
                    // 考虑根据页面不同返回不同格式的结果
                    await StartupUtil.RenderUnauthorizedExceptionAsync(httpContext, mold, ex, kernelDebug || isDiagnosticians);
                }
                catch (Exception ex)
                {
                    // 忽略客户端断开连接异常，不记录日志、不渲染错误页
                    if (ex is Microsoft.AspNetCore.Connections.ConnectionResetException)
                    {
                        // 直接退出，不处理
                        return;
                    }

                    // 其它错误
                    StartupUtil.RenderOtherException(httpContext, mold, ex, kernelDebug || isDiagnosticians, kernelStatus, kernelErrorType);
                    if (ex is EaException eaException)
                    {
                        switch (eaException.HighestLevel)
                        {
                            case ExceptionLevel.Error:
                                Logger.Error($"{rawHttpContext.Request.Path} error.", ex);
                                break;

                            case ExceptionLevel.Fatal:
                                Logger.Fatal($"{rawHttpContext.Request.Path} fatal.", ex);
                                break;

                            default:
                                Logger.Warn($"{rawHttpContext.Request.Path} warn.", ex);
                                break;
                        }
                    }
                    else
                    {
                        Logger.Error($"{rawHttpContext.Request.Path} error.", ex);
                    }
                }

                // 返回响应内容
                if (requestConfiguration != null && requestConfiguration.EnableLog && requestConfiguration.IsLogResponseBody)
                {
                    // 记录主体内容
                    responseBody = httpContext.Response.GetCapturedText();
                }
                await httpContext.Response.CopyToResponseAsync();
            }
            finally
            {
                if (start)
                {
                    Logger.Stop();
                    // 写入性能日志（耗时项树及标签聚合），由 SqliteAppender 落库到 performance 库；
                    // 与上面的 Start 门控一致，日志自身渲染时（IsUnderLogging）不记录，避免递归。
                    Logger.Timeconsuming($"DoRequest {rawHttpContext.Request.Method} {rawHttpContext.Request.Path}");
                }

                if (requestConfiguration != null && requestConfiguration.EnableLog && LogContext.Current.IsLogRequest)
                {
                    // 记录Request
                    Microsoft.AspNetCore.Http.HttpRequest rawHttpRequest = rawHttpContext.Request;
                    string pathAndQueryString = rawHttpRequest.Path;
                    if (rawHttpRequest.QueryString.HasValue)
                    {
                        pathAndQueryString += rawHttpRequest.QueryString.Value;
                    }
                    StringBuilder requestContent = new StringBuilder()
                        .Append(rawHttpRequest.Method).Append(" ").Append(pathAndQueryString).Append(" ").Append(rawHttpRequest.Protocol).AppendLine();
                    // 请求头
                    if (requestConfiguration.IsLogRequestHeaders)
                    {
                        if (rawHttpContext.Features.Get<IHttpRequestFeature>() is IHttpRequestFeature httpRequestFeature)
                        {
                            var rawHeaders = httpRequestFeature.Headers;
                            foreach (var header in rawHeaders)
                            {
                                requestContent.AppendLine($"{header.Key}: {header.Value}");
                            }
                        }
                        requestContent.AppendLine();
                    }
                    // 请求主体
                    if (requestConfiguration.IsLogRequestBody && rawHttpContext.Items.ContainsKey(HttpRequest.BODY_KEY))
                    {
                        string body = (string)rawHttpContext.Items[HttpRequest.BODY_KEY];
                        requestContent.AppendLine(body);
                    }

                    // 记录响应
                    StringBuilder responseContent = new();
                    // 响应头
                    if (requestConfiguration.IsLogResponseHeaders)
                    {
                        // 
                        foreach(var header in rawHttpContext.Response.Headers)
                        {
                            responseContent.Append(header.Key).Append(": ").AppendLine(header.Value.ToString());
                        }
                        requestContent.AppendLine();
                    }
                    // 响应主体
                    if (requestConfiguration.IsLogResponseBody && !string.IsNullOrEmpty(responseBody))
                    {
                        requestContent.AppendLine();
                        responseContent.Append(responseBody);
                    }

                    LogContext.Current.HttpStatusCode = rawHttpContext.Response.StatusCode;
                    Logger.Request(pathAndQueryString, rawHttpRequest.Method, rawHttpRequest.Headers.UserAgent, requestContent.ToString(), responseContent.ToString());
                }
            }
        }
    }
}
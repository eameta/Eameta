using Ea.Authorization;
using Ea.Logging;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 从开始到结束的中间件，处理开始时的初始化和结束时的清理
/// </summary>
public class BeginEndMiddleware
{
    private readonly RequestDelegate next;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="next"></param>
    public BeginEndMiddleware(RequestDelegate next)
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
        try
        {
            await next(context);
        }
        finally
        {
            // 清理身份
            Principal.Clear();
            // 清理HttpContext
            HttpContext.Clear();
            // 清理日志上下文
            LogContext.Clear();
        }
    }
}

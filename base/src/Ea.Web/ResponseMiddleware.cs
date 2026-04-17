using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[Obsolete]
public class ResponseMiddleware
{
    private readonly RequestDelegate next;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="next"></param>
    public ResponseMiddleware(RequestDelegate next)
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
        var originalBody = context.Response.Body;
        //using var capturing = new PartialCaptureStream(originalBody, maxCaptureBytes: 1024);
        //context.Response.Body = capturing;

        try
        {
            await next(context);
        }
        finally
        {
        }
    }
}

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

using Ea.Web.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// CSP
/// </summary>
public class CspMiddleware
{
    private readonly RequestDelegate next;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="next"></param>
    public CspMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="httpContext"></param>
    /// <returns></returns>
    public async Task Invoke(Microsoft.AspNetCore.Http.HttpContext httpContext)
    {
        Comb nonce = Comb.NewComb();
        httpContext.Items[HttpContext.ITEM_CSP_NONCE] = nonce;



        // 构建并添加 Content-Security-Policy 响应头
        var cspHeader = $"default-src 'self'; " +
                        $"script-src 'self' 'nonce-{nonce}'; " +
                        $"style-src 'self' 'nonce-{nonce}'; " +
                        $"frame-ancestors 'self';";

        httpContext.Response.Headers.Append("Content-Security-Policy", "frame-ancestors 'self';");

        httpContext.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");

        await next(httpContext);
    }
}

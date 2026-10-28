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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Ea.Web.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    static class RequestCulture
    {
        private const string DEFAULT_COOKIE_NAME = "ea_culture";

        /// <summary>
        /// 根据请求中的Cookie处理当前线程的文化区域
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="httpContext"></param>
        public static void ProcessByCultureCookie(Kernel kernel, HttpContext httpContext)
        {
            string cultureName;
            if (httpContext.Request.TryGetCookie(DEFAULT_COOKIE_NAME, out cultureName))
            {
                CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
                culture = kernel.Properties.Loading.Culture.GetCurrentUi(culture);
                Thread.CurrentThread.CurrentUICulture = culture;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="cultureInfo"></param>
        public static void SetCookie(HttpContext httpContext, CultureInfo cultureInfo)
        {
            httpContext.Response.Cookies.Append(DEFAULT_COOKIE_NAME, cultureInfo.Name, new CookieOptions() { Expires = new DateTimeOffset().AddYears(999) });
        }
    }
}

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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 检查Host是否正确
    /// </summary>
    public class HostValidationMiddleware
    {
        private readonly RequestDelegate next;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="next"></param>
        public HostValidationMiddleware(RequestDelegate next)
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
            HttpContextUtil.ParseIp(httpContext.Request, out IPAddress ipAddress, out bool isLocal);

            // 本机访问不验证
            if (isLocal)
            {
                await next(httpContext);
                return;
            }

            WebConfiguration webConfiguration;
            EaConfigurationSection eaConfigurationSection;
            using(IRunningContext runningContext = Kernel.CreateRunningContext())
            {
                eaConfigurationSection = runningContext.Kernel.Properties.ConfigurationSection;
                webConfiguration = WebConfiguration.GetCurrent(runningContext.Kernel);
            }

            if (!webConfiguration.HasExpectedHosts() || eaConfigurationSection.Authentication.ContainsDiagnosisAccessIpAddress(ipAddress.ToString()))
            {
                // 无需验证Host头，继续处理请求
                // 或者请求IP为诊断许可IP
                await next(httpContext);
                return;
            }

            // 获取请求的Host头
            var requestHost = httpContext.Request.Host.ToString();

            // 检查Host头是否合法
            if (!webConfiguration.ExpectedHostsList.Any(expectedHost => expectedHost.Equals(requestHost, System.StringComparison.OrdinalIgnoreCase)))
            {
                // 如果Host头不合法，返回400 Bad Request响应  
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsync("Invalid Host header.");
                return;
            }

            // Host头合法，继续处理请求  
            await next(httpContext);
        }
    }
}

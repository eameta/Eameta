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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public static class HttpContextUtil
    {
        const string REAL_IP = "REAL_IP";
        const string REAL_IP_IS_LOCAL = "REAL_IP_IS_LOCAL";

        /// <summary>
        /// 分析Ip地址
        /// </summary>
        /// <param name="raw"></param>
        /// <param name="ipAddress"></param>
        /// <param name="isLocal"></param>
        internal static void ParseIp(Microsoft.AspNetCore.Http.HttpRequest raw, out IPAddress ipAddress, out bool isLocal)
        {
            IPAddress realIpAddress;

            // 先查看是否有缓存
            if ((realIpAddress = raw.HttpContext.Items[REAL_IP] as IPAddress) != null)
            {
                ipAddress = realIpAddress;
                isLocal = (bool)raw.HttpContext.Items[REAL_IP_IS_LOCAL];
                return;
            }

            // Try to get the real IP from X-Forwarded-For, X-Real-IP, or X-Client-IP headers  
            var forwardedForHeader = raw.Headers["X-Forwarded-For"].ToString();
            var realIpHeader = raw.Headers["X-Real-IP"].ToString();
            var clientIpHeader = raw.Headers["X-Client-IP"].ToString();

            string realIpAddressString = null;

            if (!string.IsNullOrEmpty(forwardedForHeader))
            {
                // X-Forwarded-For can contain a comma-separated list of IPs  
                var forwardedIps = forwardedForHeader.Split(',');
                realIpAddressString = forwardedIps.FirstOrDefault()?.Trim();
            }
            else if (!string.IsNullOrEmpty(realIpHeader))
            {
                realIpAddressString = realIpHeader;
            }
            else if (!string.IsNullOrEmpty(clientIpHeader))
            {
                realIpAddressString = clientIpHeader;
            }

            if (!string.IsNullOrEmpty(realIpAddressString) && IPAddress.TryParse(realIpAddressString, out realIpAddress))
            {
                ipAddress = realIpAddress;
                // 使用反向代理的情况下，从安全角度考虑，设置本机访问恒为假
                isLocal = false;
            }
            else
            {
                ipAddress = raw.HttpContext.Connection.RemoteIpAddress;
                isLocal = IsLocal(raw.HttpContext);
            }

            // 缓存结果，提高效率
            raw.HttpContext.Items[REAL_IP] = ipAddress;
            raw.HttpContext.Items[REAL_IP_IS_LOCAL] = isLocal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        private static bool IsLocal(this Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            var connection = httpContext.Connection;
            if (connection.RemoteIpAddress != null)
            {
                if (connection.LocalIpAddress != null)
                {
                    return connection.RemoteIpAddress.Equals(connection.LocalIpAddress);
                }
                else
                {
                    return IPAddress.IsLoopback(connection.RemoteIpAddress);
                }
            }

            // for in memory TestServer or when dealing with default connection info
            if (connection.RemoteIpAddress == null && connection.LocalIpAddress == null)
            {
                return true;
            }

            return false;
        }
    }
}

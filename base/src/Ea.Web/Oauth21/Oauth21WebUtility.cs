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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Ea.Logging;
using AspNetCoreHttpRequest = Microsoft.AspNetCore.Http.HttpRequest;
using AspNetCoreHttpResponse = Microsoft.AspNetCore.Http.HttpResponse;
using AspNetCoreStatusCodes = Microsoft.AspNetCore.Http.StatusCodes;
using StringValues = Microsoft.Extensions.Primitives.StringValues;

namespace Ea.Web.Oauth21;

/// <summary>
/// OAuth 2.1 端点的 HTTP 与 JSON 辅助方法。
/// <para>
/// 这里刻意不依赖平台的页面/响应者体系，也不依赖第三方 JSON 库：
/// 端点响应结构固定（扁平对象 + 字符串/数组/数字/布尔），自带的极小 JSON 写法足以覆盖，
/// 既避免了引入依赖，也保证了输出可预期（如 <c>no-store</c>、错误码字段）。
/// </para>
/// <para>
/// 注意：<c>Ea.Web</c> 命名空间下自带 <c>HttpRequest</c>/<c>HttpResponse</c>/<c>HttpContext</c> 类，
/// 会遮蔽 ASP.NET Core 的同名类型，因此本文件统一使用别名（<c>AspNetCoreHttpRequest</c> 等）。
/// </para>
/// </summary>
internal static class Oauth21WebUtility
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 只告警一次，避免每个请求都刷日志。
    /// </summary>
    private static int virtualDirectoryWarned;

    #region 读取参数

    /// <summary>
    /// 依次从查询字符串与表单中读取参数。
    /// </summary>
    /// <param name="request">HTTP 请求。</param>
    /// <param name="name">参数名。</param>
    /// <returns>参数值；不存在时返回 null。</returns>
    internal static string ReadParameter(AspNetCoreHttpRequest request, string name)
    {
        if (request == null || string.IsNullOrEmpty(name))
        {
            return null;
        }

        StringValues query;
        if (request.Query.TryGetValue(name, out query) && query.Count > 0)
        {
            return query[0];
        }

        if (request.HasFormContentType)
        {
            StringValues form;
            if (request.Form.TryGetValue(name, out form) && form.Count > 0)
            {
                return form[0];
            }
        }

        return null;
    }

    /// <summary>
    /// 判断集合中是否存在与给定值相等的项（忽略大小写）。
    /// </summary>
    /// <param name="values">集合。</param>
    /// <param name="value">待查找的值。</param>
    /// <returns>存在时返回 true。</returns>
    internal static bool ContainsIgnoreCase(IList<string> values, string value)
    {
        if (values == null || value == null)
        {
            return false;
        }

        foreach (string item in values)
        {
            if (string.Equals(item, value, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    #endregion

    #region 基准地址

    /// <summary>
    /// 取本授权服务器的基准地址（架构 + 主机 + 应用虚拟路径）。
    /// <para>
    /// <b>部署要求：本组端点应部署在站点根。</b>RFC 8414（授权服务器元数据）与 RFC 9728（受保护资源元数据）
    /// 都规定 well-known 段插在<b>主机之后、路径之前</b>：若应用挂在虚拟目录下，issuer 会带上路径，
    /// 客户端据此推导出的 well-known 地址会落到根站点，本应用收不到该请求，
    /// 表现为客户端拿到受保护资源元数据后静默卡住、日志里看不到任何 /authorize 请求。
    /// </para>
    /// </summary>
    /// <param name="request">HTTP 请求。</param>
    /// <returns>基准地址，末尾不带斜杠。</returns>
    internal static string GetBaseUrl(AspNetCoreHttpRequest request)
    {
        string authority = request.Scheme + "://" + request.Host.Value;
        string pathBase = request.PathBase.Value;
        if (string.IsNullOrEmpty(pathBase) || pathBase == "/")
        {
            return authority;
        }

        WarnVirtualDirectoryDeployment(pathBase.TrimEnd('/'));
        return authority + pathBase.TrimEnd('/');
    }

    /// <summary>
    /// 检测到按虚拟目录部署时告警一次。
    /// </summary>
    /// <param name="applicationPath">应用虚拟路径。</param>
    private static void WarnVirtualDirectoryDeployment(string applicationPath)
    {
        if (Interlocked.Exchange(ref virtualDirectoryWarned, 1) != 0)
        {
            return;
        }

        try
        {
            Logger.Warn(
                "OAuth 2.1 端点检测到应用被部署在虚拟目录“" + applicationPath + "”之下。"
                + "RFC 8414/9728 规定 well-known 段插在主机之后、路径之前，客户端因此会去请求根站点下的 "
                + "/.well-known/oauth-authorization-server" + applicationPath + "，而不是 "
                + applicationPath + "/.well-known/oauth-authorization-server，本应用收不到该请求——"
                + "表现为客户端拿到受保护资源元数据后静默卡住、日志里看不到任何 /authorize 请求。"
                + "请把本应用部署为独立站点（站点根即应用根），或由根站点把 /.well-known/oauth-* 转发到本应用。");
        }
        catch
        {
            // 告警失败不应影响正常流程
        }
    }

    #endregion

    #region 写响应

    /// <summary>
    /// 写 JSON 响应，并统一携带 <c>Cache-Control: no-store</c>。
    /// </summary>
    /// <param name="response">HTTP 响应。</param>
    /// <param name="statusCode">状态码。</param>
    /// <param name="payload">响应内容。</param>
    internal static async Task WriteJsonAsync(AspNetCoreHttpResponse response, int statusCode, IDictionary<string, object> payload)
    {
        StringBuilder builder = new StringBuilder();
        WriteValue(builder, payload);
        await WriteBodyAsync(response, statusCode, "application/json; charset=utf-8", builder.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// 写 HTML 响应（授权登录页）。
    /// </summary>
    /// <param name="response">HTTP 响应。</param>
    /// <param name="html">HTML 文本。</param>
    internal static async Task WriteHtmlAsync(AspNetCoreHttpResponse response, string html)
    {
        await WriteBodyAsync(response, AspNetCoreStatusCodes.Status200OK, "text/html; charset=utf-8", html).ConfigureAwait(false);
    }

    /// <summary>
    /// 按 RFC 6749 第 5.2 节写错误响应。
    /// </summary>
    /// <param name="response">HTTP 响应。</param>
    /// <param name="statusCode">状态码。</param>
    /// <param name="error">错误码。</param>
    /// <param name="description">错误说明。</param>
    internal static async Task WriteErrorAsync(AspNetCoreHttpResponse response, int statusCode, string error, string description)
    {
        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "error", error },
        };
        if (!string.IsNullOrEmpty(description))
        {
            payload["error_description"] = description;
        }

        await WriteJsonAsync(response, statusCode, payload).ConfigureAwait(false);
    }

    /// <summary>
    /// 写 401 未授权响应，并带上 RFC 9728 的 <c>resource_metadata</c>。
    /// </summary>
    /// <param name="response">HTTP 响应。</param>
    /// <param name="baseUrl">授权服务器基准地址。</param>
    /// <param name="error">错误码（如 invalid_token）。</param>
    /// <param name="description">错误说明。</param>
    internal static async Task WriteUnauthorizedAsync(AspNetCoreHttpResponse response, string baseUrl, string error, string description, string headerDescription = null)
    {
        StringBuilder header = new StringBuilder("Bearer");
        if (!string.IsNullOrEmpty(error))
        {
            header.Append(" error=\"").Append(EscapeHeaderValue(error)).Append('"');
        }

        // 响应头只放机器可读的 ASCII 标识（如 invalid_token、erp_session_expired）；
        // 人类可读的中文说明只进响应体，否则 Kestrel 会以“Invalid non-ASCII ... in header”拒绝。
        if (!string.IsNullOrEmpty(headerDescription))
        {
            header.Append(", error_description=\"").Append(EscapeHeaderValue(headerDescription)).Append('"');
        }

        if (string.Equals(error, "invalid_token", StringComparison.Ordinal))
        {
            header.Append(", resource_metadata=\"")
                .Append(baseUrl)
                .Append(Oauth21WebConstant.ProtectedResourcePath)
                .Append('"');
        }

        response.Headers["WWW-Authenticate"] = header.ToString();
        await WriteErrorAsync(response, AspNetCoreStatusCodes.Status401Unauthorized, error, description).ConfigureAwait(false);
    }

    /// <summary>
    /// 写响应体。
    /// </summary>
    /// <param name="response">HTTP 响应。</param>
    /// <param name="statusCode">状态码。</param>
    /// <param name="contentType">内容类型。</param>
    /// <param name="body">响应体。</param>
    private static async Task WriteBodyAsync(AspNetCoreHttpResponse response, int statusCode, string contentType, string body)
    {
        response.StatusCode = statusCode;
        response.ContentType = contentType;
        response.Headers["Cache-Control"] = "no-store";
        response.Headers["Pragma"] = "no-cache";

        if (!string.IsNullOrEmpty(body))
        {
            // Kestrel 默认 AllowSynchronousIO=false，必须用 WriteAsync。
            byte[] bytes = Encoding.UTF8.GetBytes(body);
            await response.Body.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// 转义 HTTP 头中的引号与反斜杠。
    /// </summary>
    /// <param name="value">待转义的值。</param>
    /// <returns>转义后的值。</returns>
    private static string EscapeHeaderValue(string value)
    {
        StringBuilder builder = new StringBuilder(value.Length);
        foreach (char c in value)
        {
            switch (c)
            {
                case '\\':
                    builder.Append("\\\\");
                    break;

                case '"':
                    builder.Append("\\\"");
                    break;

                default:
                    // HTTP 头只允许 ASCII 可见字符：中文等一律降级为 '?',
                    // 否则 Kestrel 会抛 “Invalid non-ASCII or control character in header”。
                    builder.Append(c >= ' ' && c <= '~' ? c : '?');
                    break;
            }
        }

        return builder.ToString();
    }

    #endregion

    #region 极小 JSON 写值

    /// <summary>
    /// 递归写出 JSON 值。
    /// </summary>
    /// <param name="builder">目标缓冲区。</param>
    /// <param name="value">值。</param>
    private static void WriteValue(StringBuilder builder, object value)
    {
        if (value == null)
        {
            builder.Append("null");
            return;
        }

        if (value is string text)
        {
            WriteString(builder, text);
            return;
        }

        if (value is bool boolean)
        {
            builder.Append(boolean ? "true" : "false");
            return;
        }

        if (value is IDictionary<string, object> map)
        {
            builder.Append('{');
            bool first = true;
            foreach (KeyValuePair<string, object> pair in map)
            {
                if (!first)
                {
                    builder.Append(',');
                }

                WriteString(builder, pair.Key);
                builder.Append(':');
                WriteValue(builder, pair.Value);
                first = false;
            }

            builder.Append('}');
            return;
        }

        if (value is IEnumerable sequence)
        {
            builder.Append('[');
            bool first = true;
            foreach (object item in sequence)
            {
                if (!first)
                {
                    builder.Append(',');
                }

                WriteValue(builder, item);
                first = false;
            }

            builder.Append(']');
            return;
        }

        if (value is DateTimeOffset offset)
        {
            WriteString(builder, offset.ToString("O", CultureInfo.InvariantCulture));
            return;
        }

        // 数字与其他可转换类型
        builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// 写出 JSON 字符串（含转义）。
    /// </summary>
    /// <param name="builder">目标缓冲区。</param>
    /// <param name="text">文本。</param>
    private static void WriteString(StringBuilder builder, string text)
    {
        builder.Append('"');
        if (text != null)
        {
            foreach (char c in text)
            {
                switch (c)
                {
                    case '"':
                        builder.Append("\\\"");
                        break;

                    case '\\':
                        builder.Append("\\\\");
                        break;

                    case '\n':
                        builder.Append("\\n");
                        break;

                    case '\r':
                        builder.Append("\\r");
                        break;

                    case '\t':
                        builder.Append("\\t");
                        break;

                    default:
                        if (c < ' ')
                        {
                            builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            builder.Append(c);
                        }

                        break;
                }
            }
        }

        builder.Append('"');
    }

    #endregion
}

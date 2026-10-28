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
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ea.Authorization;
using Ea.Mcp;
using Ea.Web.Configuration;
using Ea.Web.Oauth21;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace Ea.Web.Mcp;

/// <summary>
/// MCP（Model Context Protocol）端点的传输基类：<c>POST &lt;endpoint&gt;</c>，JSON-RPC 2.0。
/// <para>
/// 按协议版本 <c>2026-07-28</c> 的 <b>Streamable HTTP</b> 传输实现，形态为“无状态”：
/// 没有协议级会话（不接受、也不下发 <c>Mcp-Session-Id</c>），没有独立 GET 流
/// （<c>GET</c>/<c>DELETE</c> 一律 405），每个请求自带协议版本与客户端信息
/// （请求体 <c>params._meta</c> + <c>MCP-Protocol-Version</c> 头）。请求一律以单个 JSON 对象应答，
/// 不提供 <c>text/event-stream</c> 流。
/// </para>
/// <para>
/// 同时按 <b>dual-era</b> 服务 legacy 客户端（<c>2025-11-25</c> / <c>2025-06-18</c>）：代际由
/// <see cref="McpServer.DetectProtocolEra"/> 依“客户端如何打开”判定，<c>initialize</c> /
/// <c>notifications/initialized</c> / <c>ping</c> 走 legacy 语义；legacy 请求不校验 modern 专有的
/// <c>Mcp-Method</c> / <c>Mcp-Name</c> 头，结果裁掉 modern 专有字段。legacy 侧同样不建立会话、
/// 不下发 <c>Mcp-Session-Id</c>，<c>GET</c> / <c>DELETE</c> 仍按规范回 405。
/// </para>
/// <para>
/// 处理顺序：<b>Origin 校验</b>（防 DNS rebinding，无效即 403）→ <b>认证</b>
/// （<see cref="Oauth21ToolAuthenticationFilter"/> 校验 <c>Authorization: Bearer</c>，
/// 并由本基类注入平台身份，失败即 401）→ 报文解析 → <b>代际判定与请求头校验</b>
/// （modern 校验 <c>MCP-Protocol-Version</c>/<c>Mcp-Method</c>/<c>Mcp-Name</c>，规则见
/// <see cref="McpServer.CheckProtocolVersionHeader"/> 等方法；legacy 只判版本头是否是已知的旧版本）→ 分派给
/// <see cref="McpServer"/>。本基类只负责传输（报文解析/序列化与错误码映射）。
/// </para>
/// <para>
/// <b>端点 = 传输 + 一组工具</b>：平台端点（<c>/mcp</c>，见 <c>McpController</c>）与插件端点
/// （如设计器的 <c>/designmcp</c>）都继承本基类，只在自己的 action 上声明路径并实现
/// <see cref="CreateServer"/>；工具集与端点身份由 <see cref="McpServer"/> 侧决定，
/// 传输语义因此在所有端点上完全一致。
/// </para>
/// </summary>
public abstract class AbstractMcpController : ControllerBase
{
    /// <summary>
    /// JSON-RPC 解析错误。
    /// </summary>
    private const int JsonRpcParseError = -32700;

    /// <summary>
    /// JSON-RPC 请求无效。
    /// </summary>
    private const int JsonRpcInvalidRequest = -32600;

    /// <summary>
    /// JSON-RPC 方法不存在。
    /// </summary>
    private const int JsonRpcMethodNotFound = -32601;

    /// <summary>
    /// JSON-RPC 内部错误。
    /// </summary>
    private const int JsonRpcInternalError = -32603;

    /// <summary>
    /// 请求头：来源。
    /// </summary>
    private const string OriginHeader = "Origin";

    /// <summary>
    /// 请求参数中的元数据字段名。
    /// </summary>
    private const string MetaFieldName = "_meta";

    /// <summary>
    /// 创建本端点使用的 MCP 服务器（决定工具集与端点身份）。
    /// </summary>
    /// <returns>MCP 服务器。</returns>
    protected abstract McpServer CreateServer();

    /// <summary>
    /// 处理 MCP 请求（<c>POST</c>）。
    /// </summary>
    protected async Task HandlePostAsync()
    {
        // 1) Origin 校验：来源无效直接 403（规范 MUST），避免 DNS rebinding。
        if (!await ValidateOriginAsync().ConfigureAwait(false))
        {
            return;
        }

        // 2) 入口认证：校验 Bearer 访问令牌并取回平台身份；失败时过滤器已写出 401。
        string baseUrl = Oauth21WebUtility.GetBaseUrl(Request);
        Principal principal = await Oauth21ToolAuthenticationFilter.AuthenticateAsync(HttpContext, baseUrl).ConfigureAwait(false);
        if (principal == null)
        {
            return;
        }

        // 身份必须在本方法的执行流里注入：AsyncLocal 的写入只向下游传播，
        // 在被 await 的过滤方法内部设置，这里及之后的处理读不到（会退化为“未认证”）。
        Principal.SetCurrent(principal);

        // 3) 读取并解析请求体。新版协议每请求独立，无会话、无前序状态。
        string body = await ReadRequestBodyAsync().ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body))
        {
            await WriteJsonRpcMessageErrorAsync(StatusCodes.Status400BadRequest, null, JsonRpcParseError, "Parse error: empty body.").ConfigureAwait(false);
            return;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException ex)
        {
            await WriteJsonRpcMessageErrorAsync(StatusCodes.Status400BadRequest, null, JsonRpcParseError, "Parse error: " + ex.Message).ConfigureAwait(false);
            return;
        }

        using (document)
        {
            await DispatchAsync(document.RootElement).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// 旧版（2025-11-25 及更早）客户端用于建立独立 SSE 流的 GET 入口：新版协议已移除该机制，按规范回 405。
    /// </summary>
    protected void HandleGet()
    {
        WriteMethodNotAllowed();
    }

    /// <summary>
    /// 旧版（2025-11-25 及更早）客户端用于终止会话的 DELETE 入口：新版协议没有会话，按规范回 405。
    /// </summary>
    protected void HandleDelete()
    {
        WriteMethodNotAllowed();
    }

    /// <summary>
    /// 分发一条 JSON-RPC 消息。
    /// </summary>
    /// <param name="root">请求根元素。</param>
    private async Task DispatchAsync(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            await WriteJsonRpcMessageErrorAsync(StatusCodes.Status400BadRequest, null, JsonRpcInvalidRequest, "Invalid Request: expected a request object.").ConfigureAwait(false);
            return;
        }

        string method = ReadString(root, "method");
        if (string.IsNullOrEmpty(method))
        {
            await WriteJsonRpcMessageErrorAsync(StatusCodes.Status400BadRequest, null, JsonRpcInvalidRequest, "Invalid Request: missing method.").ConfigureAwait(false);
            return;
        }

        object id;
        bool hasId = TryReadId(root, out id);

        JsonElement parameters;
        bool hasParameters = root.TryGetProperty("params", out parameters)
            && parameters.ValueKind == JsonValueKind.Object;

        // 协议版本：请求头与请求体 _meta 共同决定代际——带 modern 每请求元数据的请求按无状态语义服务，
        // initialize 那一代（legacy）不要求这两个头，因此按代际分别校验（见 McpServer.DetectProtocolEra）。
        string headerVersion = ReadHeader(McpServer.ProtocolVersionHeader);
        string metaVersion = hasParameters
            ? McpServer.ReadProtocolVersion(ReadDictionary(parameters, MetaFieldName))
            : null;
        McpProtocolEra era = McpServer.DetectProtocolEra(headerVersion, metaVersion, method);

        if (era == McpProtocolEra.Modern)
        {
            // modern：MCP-Protocol-Version 头必填，且必须与请求体 _meta 声明的一致。
            string versionError = McpServer.CheckProtocolVersionHeader(headerVersion, metaVersion);
            if (versionError != null)
            {
                await WriteHeaderMismatchAsync(id, versionError).ConfigureAwait(false);
                return;
            }

            if (!McpServer.IsSupportedVersion(headerVersion))
            {
                await WriteJsonRpcErrorAsync(StatusCodes.Status400BadRequest, id, McpServer.CreateUnsupportedVersionError(headerVersion)).ConfigureAwait(false);
                return;
            }
        }
        else if (era == McpProtocolEra.Unknown)
        {
            // 版本头非空却完全无法识别：按不支持版本处理，并回带服务端支持的全部版本（含 legacy）。
            await WriteJsonRpcErrorAsync(StatusCodes.Status400BadRequest, id, McpServer.CreateUnsupportedVersionError(headerVersion)).ConfigureAwait(false);
            return;
        }

        // 通知（无 id）：按传输约定回 202 且不带响应体。
        if (!hasId)
        {
            Response.StatusCode = StatusCodes.Status202Accepted;
            Response.Headers["Cache-Control"] = "no-store";
            return;
        }

        // Mcp-Method / Mcp-Name 是 modern 的传输约定，legacy 请求不带、也不校验。
        string bodyName = hasParameters ? ReadString(parameters, "name") : null;
        if (era == McpProtocolEra.Modern)
        {
            // 标准请求头：Mcp-Method 必填且与请求体 method 一致。
            string methodError = McpServer.CheckMethodHeader(ReadHeader(McpServer.MethodHeader), method);
            if (methodError != null)
            {
                await WriteHeaderMismatchAsync(id, methodError).ConfigureAwait(false);
                return;
            }

            // tools/call 还需 Mcp-Name 与请求体 params.name 一致（值可能以 Base64 哨兵编码）。
            if (string.Equals(method, McpServer.MethodToolsCall, StringComparison.Ordinal))
            {
                string nameError = McpServer.CheckNameHeader(
                    McpServer.DecodeHeaderValue(ReadHeader(McpServer.NameHeader)),
                    bodyName);
                if (nameError != null)
                {
                    await WriteHeaderMismatchAsync(id, nameError).ConfigureAwait(false);
                    return;
                }
            }
        }

        bool legacy = era == McpProtocolEra.Legacy;
        IDictionary<string, object> arguments = hasParameters ? ReadDictionary(parameters, "arguments") : null;
        object result;
        try
        {
            McpServer server = CreateServer();
            switch (method)
            {
                case McpServer.MethodDiscover:
                    if (legacy)
                    {
                        // server/discover 是 modern 的方法，legacy 客户端不应调用。
                        await WriteJsonRpcMessageErrorAsync(StatusCodes.Status404NotFound, id, JsonRpcMethodNotFound, "Method not found: " + method).ConfigureAwait(false);
                        return;
                    }

                    result = server.Discover();
                    break;

                case McpServer.MethodInitialize:
                    // legacy 握手（modern 不会走到这里，见 DetectProtocolEra）：按协商结果回协议版本。
                    result = server.InitializeLegacy(McpServer.NegotiateLegacyVersion(
                        hasParameters ? ReadString(parameters, "protocolVersion") : null));
                    break;

                case McpServer.MethodPing:
                    result = server.PingLegacy();
                    break;

                case McpServer.MethodToolsList:
                    result = legacy ? server.ToolsListLegacy() : server.ToolsList();
                    break;

                case McpServer.MethodToolsCall:
                    result = legacy ? server.CallToolLegacy(bodyName, arguments) : server.CallTool(bodyName, arguments);
                    break;

                default:
                    // 未实现的方法必须回 HTTP 404，并带 JSON-RPC error，以便与"该地址不是 MCP 端点"的 404 区分。
                    await WriteJsonRpcMessageErrorAsync(StatusCodes.Status404NotFound, id, JsonRpcMethodNotFound, "Method not found: " + method).ConfigureAwait(false);
                    return;
            }
        }
        catch (Exception ex)
        {
            await WriteJsonRpcMessageErrorAsync(StatusCodes.Status500InternalServerError, id, JsonRpcInternalError, "Internal error: " + ex.Message).ConfigureAwait(false);
            return;
        }

        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "jsonrpc", "2.0" },
            { "id", id },
            { "result", result },
        };
        await Oauth21WebUtility.WriteJsonAsync(Response, StatusCodes.Status200OK, payload).ConfigureAwait(false);
    }

    /// <summary>
    /// 校验 <c>Origin</c> 请求头（防 DNS rebinding）。
    /// <para>
    /// 白名单与 <c>HostValidationMiddleware</c> 同源：使用 <c>Ea.Web</c> 节的 <c>ExpectedHosts</c> 配置。
    /// 未配置期望 Host、请求来自本机或诊断许可 IP 时不启用校验；不带 <c>Origin</c> 的非浏览器客户端照常放行。
    /// </para>
    /// </summary>
    /// <returns>校验通过返回 true；不通过时已写出 403。</returns>
    private async Task<bool> ValidateOriginAsync()
    {
        StringValues origins = Request.Headers[OriginHeader];
        if (origins.Count == 0 || string.IsNullOrWhiteSpace(origins[0]))
        {
            return true;
        }

        HttpContextUtil.ParseIp(Request, out IPAddress ipAddress, out bool isLocal);
        if (isLocal)
        {
            return true;
        }

        WebConfiguration webConfiguration;
        EaConfigurationSection eaConfigurationSection;
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            eaConfigurationSection = runningContext.Kernel.Properties.ConfigurationSection;
            webConfiguration = WebConfiguration.GetCurrent(runningContext.Kernel);
        }

        if (!webConfiguration.HasExpectedHosts()
            || eaConfigurationSection.Authentication.ContainsDiagnosisAccessIpAddress(ipAddress.ToString()))
        {
            return true;
        }

        // 多个 Origin 值属异常请求，直接判为无效。
        if (origins.Count == 1 && IsAllowedOrigin(origins[0], webConfiguration.ExpectedHostsList))
        {
            return true;
        }

        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "jsonrpc", "2.0" },
            { "id", null },
            {
                "error", new Dictionary<string, object>
                {
                    { "code", JsonRpcInvalidRequest },
                    { "message", "Forbidden origin: " + origins[0] },
                }
            },
        };
        await Oauth21WebUtility.WriteJsonAsync(Response, StatusCodes.Status403Forbidden, payload).ConfigureAwait(false);
        return false;
    }

    /// <summary>
    /// 判断 <c>Origin</c> 是否落在期望 Host 白名单内。
    /// </summary>
    /// <param name="origin">Origin 头值。</param>
    /// <param name="expectedHosts">期望 Host 白名单。</param>
    /// <returns>允许时返回 true。</returns>
    private static bool IsAllowedOrigin(string origin, IList<string> expectedHosts)
    {
        Uri uri;
        if (!Uri.TryCreate(origin, UriKind.Absolute, out uri) || string.IsNullOrEmpty(uri.Authority))
        {
            return false;
        }

        foreach (string expectedHost in expectedHosts)
        {
            // 白名单项可能带端口（authority 比）也可能省略端口（host 比）。
            if (string.Equals(expectedHost, uri.Authority, StringComparison.OrdinalIgnoreCase)
                || string.Equals(expectedHost, uri.Host, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 读取单个请求头值。
    /// </summary>
    /// <param name="name">头名。</param>
    /// <returns>头值；不存在或为空时返回 null。</returns>
    private string ReadHeader(string name)
    {
        StringValues values = Request.Headers[name];
        if (values.Count == 0)
        {
            return null;
        }

        string value = values[0];
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>
    /// 写 <c>HeaderMismatchError</c>（400 + 错误码 -32020）响应。
    /// </summary>
    /// <param name="id">请求标识。</param>
    /// <param name="message">错误说明。</param>
    private Task WriteHeaderMismatchAsync(object id, string message)
    {
        return WriteJsonRpcErrorAsync(StatusCodes.Status400BadRequest, id, McpServer.CreateHeaderMismatchError(message));
    }

    /// <summary>
    /// 写 JSON-RPC 错误响应（error 对象由调用方给定）。
    /// </summary>
    /// <param name="statusCode">HTTP 状态码。</param>
    /// <param name="id">请求标识。</param>
    /// <param name="error">error 对象。</param>
    private Task WriteJsonRpcErrorAsync(int statusCode, object id, IDictionary<string, object> error)
    {
        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "jsonrpc", "2.0" },
            { "id", id },
            { "error", error },
        };

        return Oauth21WebUtility.WriteJsonAsync(Response, statusCode, payload);
    }

    /// <summary>
    /// 写 JSON-RPC 错误响应（由错误码与说明组装 error 对象）。
    /// </summary>
    /// <param name="statusCode">HTTP 状态码。</param>
    /// <param name="id">请求标识。</param>
    /// <param name="code">错误码。</param>
    /// <param name="message">错误说明。</param>
    private Task WriteJsonRpcMessageErrorAsync(int statusCode, object id, int code, string message)
    {
        return WriteJsonRpcErrorAsync(
            statusCode,
            id,
            new Dictionary<string, object>
            {
                { "code", code },
                { "message", message },
            });
    }

    /// <summary>
    /// 写 405 响应（新版协议下 <c>GET</c>/<c>DELETE</c> 不再使用）。
    /// </summary>
    private void WriteMethodNotAllowed()
    {
        Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
        Response.Headers["Allow"] = "POST";
    }

    /// <summary>
    /// 读取请求标识（字符串或数字，原样回写）。
    /// </summary>
    /// <param name="root">请求根元素。</param>
    /// <param name="id">请求标识。</param>
    /// <returns>存在 id 时返回 true。</returns>
    private static bool TryReadId(JsonElement root, out object id)
    {
        id = null;
        JsonElement element;
        if (!root.TryGetProperty("id", out element) || element.ValueKind == JsonValueKind.Null)
        {
            return false;
        }

        id = ToClrValue(element);
        return true;
    }

    /// <summary>
    /// 读取字符串字段。
    /// </summary>
    /// <param name="element">容器元素。</param>
    /// <param name="name">字段名。</param>
    /// <returns>字段值。</returns>
    private static string ReadString(JsonElement element, string name)
    {
        JsonElement value;
        if (!element.TryGetProperty(name, out value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return value.GetString();
    }

    /// <summary>
    /// 读取对象字段为字典。
    /// </summary>
    /// <param name="element">容器元素。</param>
    /// <param name="name">字段名。</param>
    /// <returns>字典。</returns>
    private static IDictionary<string, object> ReadDictionary(JsonElement element, string name)
    {
        JsonElement value;
        if (!element.TryGetProperty(name, out value) || value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        Dictionary<string, object> result = new Dictionary<string, object>();
        foreach (JsonProperty property in value.EnumerateObject())
        {
            result[property.Name] = ToClrValue(property.Value);
        }

        return result;
    }

    /// <summary>
    /// 把 JSON 元素展开成 CLR 原语/容器。
    /// </summary>
    /// <param name="element">JSON 元素。</param>
    /// <returns>CLR 值。</returns>
    private static object ToClrValue(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.String:
                return element.GetString();

            case JsonValueKind.Number:
                long integer;
                return element.TryGetInt64(out integer) ? integer : element.GetDouble();

            case JsonValueKind.True:
                return true;

            case JsonValueKind.False:
                return false;

            case JsonValueKind.Object:
                Dictionary<string, object> map = new Dictionary<string, object>();
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    map[property.Name] = ToClrValue(property.Value);
                }

                return map;

            case JsonValueKind.Array:
                List<object> items = new List<object>();
                foreach (JsonElement item in element.EnumerateArray())
                {
                    items.Add(ToClrValue(item));
                }

                return items;

            default:
                return null;
        }
    }

    /// <summary>
    /// 读取请求体文本。
    /// </summary>
    /// <returns>请求体文本。</returns>
    private async Task<string> ReadRequestBodyAsync()
    {
        // 前面的中间件可能已消费过 InputStream，先复位到起点再整体读取。
        if (Request.Body.CanSeek)
        {
            Request.Body.Position = 0;
        }

        using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, false, 1024, true))
        {
            return await reader.ReadToEndAsync().ConfigureAwait(false);
        }
    }
}

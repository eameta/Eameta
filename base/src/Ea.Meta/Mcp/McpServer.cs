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
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ea.AI;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Logging;
using Ea.Operational;

namespace Ea.Mcp;

/// <summary>
/// 极简 MCP 服务器语义，按协议版本 <c>2026-07-28</c> 的<b>无状态（modern）</b>形态实现：
/// 无 <c>initialize</c> 握手、无协议级会话、无服务端推送流，每个请求自带协议版本与客户端信息。
/// <para>
/// 该类型只表达 MCP 业务与工具，<b>不含任何 HTTP / JSON-RPC 传输逻辑</b>——传输由
/// <c>Ea.Web.Mcp</c> 承担，返回值一律为可由调用方序列化的 <see cref="IDictionary{TKey, TValue}"/> 结构。
/// </para>
/// <para>
/// 当前实现的 RPC：
/// <list type="bullet">
/// <item><description><c>server/discover</c>：公布支持的协议版本、能力与服务器身份（规范要求必须实现）；</description></item>
/// <item><description><c>tools/list</c>：发布工具清单；</description></item>
/// <item><description><c>tools/call</c>：执行工具。</description></item>
/// </list>
/// 当前工具集：
/// <list type="bullet">
/// <item><description><c>echo</c>：回显文本，验证 JSON-RPC 链路；</description></item>
/// <item><description><c>whoami</c>：返回当前注入的平台登录身份，<b>直接验证“令牌 → 身份注入”链路</b>。</description></item>
/// <item><description><c>list_entities</c>：列出当前身份可访问（具备查询操作权限）的表单/实体，可按模块分类筛选；名称一律为短键（ShortKey），不暴露真实表名；</description></item>
/// <item><description><c>get_entity_schema</c>：获取指定表单/实体的详细元数据（字段、主键、表描述与查询操作）；入参与输出一律为短键；字段的引用关系以 <c>references</c> 数组给出（<c>kind</c> 为 <c>sicite|bicite|intcite</c>，<c>role</c> 为 <c>id|target</c>；单表引用给出单值 <c>entity</c>，多表引用 bicite 给出 <c>entities</c>（点选目标）、<c>targetTags</c>（目标标签短键）与 <c>targetCount</c>（目标总数，标签型目标不展开））；</description></item>
/// <item><description><c>search_metadata</c>：按关键词搜索可访问的表单/实体、字段、查询操作、所属模块与实体标签；名称一律为短键，命中来源分别以 <c>entityMatched</c> / <c>moduleMatched</c> / <c>tagMatched</c> 标注。</description></item>
/// <item><description><c>query_records</c>：按结构化条件分页查询记录列表，返回记录数组、总条数与分页信息；条件、排序与返回列一律用字段短键，且限在该查询操作的可读字段范围内；</description></item>
/// <item><description><c>get_record</c>：按主键获取单条记录详情（同样只返回该查询操作可读的字段，并校验记录落在操作的数据范围内）；</description></item>
/// <item><description><c>aggregate_records</c>：按结构化条件执行简单聚合（sum/avg/min/max/count），可用字段短键分组。</description></item>
/// </list>
/// 后续如需接入平台的 AI 工具/数据查询能力，在此处新增工具定义与分支即可，不影响传输层。
/// </para>
/// <para>
/// 自 <c>2026-07-28</c> 起协议层面不再有会话：需要跨调用保存状态的服务端应自行铸造句柄，
/// 并以普通工具参数的形式在调用间传递（见 SEP-2567）。本类型因此保持完全无状态，
/// 任何请求都不依赖前序请求。
/// </para>
/// <para>
/// 同时按规范允许的 <b>dual-era</b> 形态服务 legacy 客户端（<c>2025-11-25</c> / <c>2025-06-18</c>）：
/// 代际由“客户端如何打开”决定（见 <see cref="DetectProtocolEra"/>），
/// <c>initialize</c> / <c>notifications/initialized</c> / <c>ping</c> 走 legacy 语义，
/// <c>tools/list</c> / <c>tools/call</c> 在 legacy 下裁掉 modern 专有字段后再返回。
/// legacy 侧不下发 <c>Mcp-Session-Id</c>、也不提供独立 SSE 流。
/// </para>
/// <para>
/// 实现上按职责拆成三个类型：本类型是端点的总体入口（协议协商、header 校验、RPC 分派、工具清单发布与共享辅助），
/// 元数据工具（<c>list_entities</c> / <c>get_entity_schema</c> / <c>search_metadata</c>）见 <see cref="McpMetadataTools"/>，
/// 记录数据工具（<c>query_records</c> / <c>get_record</c> / <c>aggregate_records</c>）见 <see cref="McpRecordTools"/>；
/// 工具入参名、指标名与分页阈值等常量由本类型统一持有（<c>internal</c>），供两个实现类直接引用。
/// </para>
/// <para>
/// <b>工具集可插拔</b>：除内置工具外，端点还接受 <see cref="IMcpToolProvider"/> 形式的扩展工具集
/// （见 <see cref="McpServer(bool, IMcpToolProvider[])"/>）；扩展工具只产出文本，结果结构与端点身份
/// 仍由本类型统一构造。端点身份（<c>serverInfo</c> / <c>instructions</c>）同样可由扩展工具集自报——
/// 设计器端点 <c>/designmcp</c> 正是以此方式只发布设计期工具、并自报设计器身份。
/// </para>
/// </summary>
public sealed class McpServer
{
    /// <summary>
    /// 扩展工具集（按传入顺序发布，先出现者优先；为空表示端点只有内置工具）。
    /// </summary>
    private readonly IMcpToolProvider[] toolProviders;

    /// <summary>
    /// 是否发布内置工具（<c>echo</c> / <c>whoami</c> 与元数据、记录数据工具）。
    /// </summary>
    private readonly bool includeBuiltInTools;

    /// <summary>
    /// 创建默认端点：只发布内置工具，使用本类型的默认身份。
    /// </summary>
    public McpServer()
        : this(true, null)
    {
    }

    /// <summary>
    /// 按给定工具集创建端点。
    /// </summary>
    /// <param name="includeBuiltInTools">是否发布内置工具；为 false 时端点只发布 <paramref name="toolProviders"/> 的工具。</param>
    /// <param name="toolProviders">扩展工具集（可为 null 表示无扩展工具）。</param>
    public McpServer(bool includeBuiltInTools, params IMcpToolProvider[] toolProviders)
    {
        this.includeBuiltInTools = includeBuiltInTools;
        this.toolProviders = toolProviders == null
                                    ? new IMcpToolProvider[0]
                                    : toolProviders;
    }

    /// <summary>
    /// 本服务器支持的 MCP 协议版本。
    /// </summary>
    public const string ProtocolVersion = "2026-07-28";

    /// <summary>
    /// 服务器名称（向客户端标识用）。
    /// </summary>
    public const string ServerName = "eameta-mcp";

    /// <summary>
    /// 服务器版本（向客户端标识用）。
    /// </summary>
    public const string ServerVersion = "1.0.0";

    /// <summary>
    /// 服务器说明文本：modern 的 <c>server/discover</c> 与 legacy 的 <c>initialize</c> 结果都会回带。
    /// </summary>
    public const string Instructions = "Eameta 平台 MCP 端点：提供平台工具（表单/实体元数据查询与检索、数据记录查询与聚合）的调用入口。";

    /// <summary>
    /// RPC 方法名：查询服务器能力与支持的协议版本。
    /// </summary>
    public const string MethodDiscover = "server/discover";

    /// <summary>
    /// RPC 方法名：工具清单。
    /// </summary>
    public const string MethodToolsList = "tools/list";

    /// <summary>
    /// RPC 方法名：调用工具。
    /// </summary>
    public const string MethodToolsCall = "tools/call";

    /// <summary>
    /// RPC 方法名：旧版（2025-11-25 及更早）的初始化握手。
    /// </summary>
    public const string MethodInitialize = "initialize";

    /// <summary>
    /// RPC 方法名：旧版初始化完成通知。
    /// </summary>
    public const string MethodInitialized = "notifications/initialized";

    /// <summary>
    /// RPC 方法名：旧版心跳。
    /// </summary>
    public const string MethodPing = "ping";

    /// <summary>
    /// <c>_meta</c> 键：请求使用的协议版本。
    /// </summary>
    public const string MetaProtocolVersion = "io.modelcontextprotocol/protocolVersion";

    /// <summary>
    /// <c>_meta</c> 键：客户端身份信息。
    /// </summary>
    public const string MetaClientInfo = "io.modelcontextprotocol/clientInfo";

    /// <summary>
    /// <c>_meta</c> 键：客户端能力。
    /// </summary>
    public const string MetaClientCapabilities = "io.modelcontextprotocol/clientCapabilities";

    /// <summary>
    /// <c>_meta</c> 键：服务器身份信息。
    /// </summary>
    public const string MetaServerInfo = "io.modelcontextprotocol/serverInfo";

    /// <summary>
    /// 请求头名：协议版本（值须与请求体 <c>_meta</c> 中的版本一致）。
    /// </summary>
    public const string ProtocolVersionHeader = "MCP-Protocol-Version";

    /// <summary>
    /// 请求头名：方法名（值须与请求体 <c>method</c> 一致）。
    /// </summary>
    public const string MethodHeader = "Mcp-Method";

    /// <summary>
    /// 请求头名：工具/资源名（值须与请求体 <c>params.name</c>、<c>params.uri</c> 一致）。
    /// </summary>
    public const string NameHeader = "Mcp-Name";

    /// <summary>
    /// 请求头中 Base64 编码值的哨兵前缀。
    /// </summary>
    public const string Base64Prefix = "=?base64?";

    /// <summary>
    /// 请求头中 Base64 编码值的哨兵后缀。
    /// </summary>
    public const string Base64Suffix = "?=";

    /// <summary>
    /// 工具名：回显。
    /// </summary>
    public const string ToolEcho = "echo";

    /// <summary>
    /// 工具名：当前身份。
    /// </summary>
    public const string ToolWhoAmI = "whoami";

    /// <summary>
    /// 工具名：列出当前身份可访问的表单/实体。
    /// </summary>
    public const string ToolListEntities = "list_entities";

    /// <summary>
    /// 工具名：获取表单/实体的详细元数据。
    /// </summary>
    public const string ToolGetEntitySchema = "get_entity_schema";

    /// <summary>
    /// 工具名：按关键词搜索元数据。
    /// </summary>
    public const string ToolSearchMetadata = "search_metadata";

    /// <summary>
    /// 工具参数名：模块分类。
    /// </summary>
    internal const string ArgumentCategory = "category";

    /// <summary>
    /// 工具参数名：表单/实体名。
    /// </summary>
    internal const string ArgumentEntityName = "entity_name";

    /// <summary>
    /// 工具名：按条件查询记录列表。
    /// </summary>
    public const string ToolQueryRecords = "query_records";

    /// <summary>
    /// 工具名：获取单条记录详情。
    /// </summary>
    public const string ToolGetRecord = "get_record";

    /// <summary>
    /// 工具名：执行简单聚合（求和、计数、平均等）。
    /// </summary>
    public const string ToolAggregateRecords = "aggregate_records";

    /// <summary>
    /// 工具参数名：关键词。
    /// </summary>
    internal const string ArgumentKeyword = "keyword";

    /// <summary>
    /// 工具参数名：查询操作短键（可选，缺省用该表上的默认查询操作）。
    /// </summary>
    internal const string ArgumentOperation = "operation";

    /// <summary>
    /// 工具参数名：结构化过滤条件。
    /// </summary>
    internal const string ArgumentFilter = "filter";

    /// <summary>
    /// 工具参数名：页码（从 1 起）。
    /// </summary>
    internal const string ArgumentPage = "page";

    /// <summary>
    /// 工具参数名：每页记录数。
    /// </summary>
    internal const string ArgumentPageSize = "page_size";

    /// <summary>
    /// 工具参数名：排序。
    /// </summary>
    internal const string ArgumentSort = "sort";

    /// <summary>
    /// 工具参数名：返回列（字段短键）。
    /// </summary>
    internal const string ArgumentFields = "fields";

    /// <summary>
    /// 工具参数名：记录标识（主键）。
    /// </summary>
    internal const string ArgumentRecordId = "record_id";

    /// <summary>
    /// 工具参数名：分组字段（字段短键）。
    /// </summary>
    internal const string ArgumentGroupBy = "group_by";

    /// <summary>
    /// 工具参数名：聚合指标。
    /// </summary>
    internal const string ArgumentMetrics = "metrics";

    /// <summary>
    /// 聚合操作名：计数。
    /// </summary>
    internal const string MetricCount = "count";

    /// <summary>
    /// 聚合操作名：求和。
    /// </summary>
    internal const string MetricSum = "sum";

    /// <summary>
    /// 聚合操作名：平均。
    /// </summary>
    internal const string MetricAverage = "avg";

    /// <summary>
    /// 聚合操作名：最小。
    /// </summary>
    internal const string MetricMin = "min";

    /// <summary>
    /// 聚合操作名：最大。
    /// </summary>
    internal const string MetricMax = "max";

    /// <summary>
    /// 记录查询的默认每页记录数。
    /// </summary>
    internal const int DefaultPageSize = 50;

    /// <summary>
    /// 记录查询允许的最大每页记录数（避免一次拉取过多数据）。
    /// </summary>
    internal const int MaxPageSize = 500;

    /// <summary>
    /// 分组聚合结果的默认上限（分组行数），超过即提示截断。
    /// </summary>
    internal const int MaxAggregateGroups = 1000;

    /// <summary>
    /// 结果类型取值：完整结果（与之相对的是多轮往返的 <c>input_required</c>）。
    /// </summary>
    public const string ResultTypeComplete = "complete";

    /// <summary>
    /// JSON-RPC 错误码：请求头与请求体不一致（含必需头缺失、取值不匹配），见 MCP 2026-07-28。
    /// </summary>
    public const int ErrorHeaderMismatch = -32020;

    /// <summary>
    /// JSON-RPC 错误码：不支持的协议版本，见 MCP 2026-07-28。
    /// </summary>
    public const int ErrorUnsupportedProtocolVersion = -32022;

    /// <summary>
    /// 列表类结果的缓存新鲜度（毫秒）。
    /// </summary>
    private const int ListTtlMs = 60000;

    /// <summary>
    /// 列表类结果的缓存范围。列表结果可能随授权主体变化，因此不放入共享缓存。
    /// </summary>
    private const string ListCacheScope = "private";

    /// <summary>
    /// 支持的协议版本清单。
    /// </summary>
    private static readonly string[] supportedVersions = new string[] { ProtocolVersion };

    /// <summary>
    /// 本服务器支持的协议版本清单。
    /// </summary>
    public static IReadOnlyList<string> SupportedVersions => supportedVersions;

    /// <summary>
    /// 本服务器支持的 legacy 协议版本清单（dual-era 的协商范围，按新到旧排列）。
    /// </summary>
    private static readonly string[] supportedLegacyVersions = new string[] { "2025-11-25", "2025-06-18" };

    /// <summary>
    /// 本服务器认可的 legacy 协议版本清单（含协商范围之外的更早历史版本）：
    /// 更早版本的客户端仍按 legacy 语义服务，只是协商结果取 <see cref="SupportedLegacyVersions"/> 中的最高者。
    /// </summary>
    private static readonly string[] knownLegacyVersions = new string[] { "2025-11-25", "2025-06-18", "2025-03-26", "2024-11-05" };

    /// <summary>
    /// 本服务器支持的全部协议版本（modern + legacy），用于在错误响应中告知客户端可选版本。
    /// </summary>
    private static readonly string[] allSupportedVersions = CreateAllSupportedVersions();

    /// <summary>
    /// 本服务器支持的 legacy 协议版本清单。
    /// </summary>
    public static IReadOnlyList<string> SupportedLegacyVersions => supportedLegacyVersions;

    /// <summary>
    /// 判断给定版本是否在 legacy 协商范围内。
    /// </summary>
    /// <param name="protocolVersion">协议版本。</param>
    /// <returns>在范围内返回 true。</returns>
    public static bool IsSupportedLegacyVersion(string protocolVersion)
    {
        return ContainsVersion(supportedLegacyVersions, protocolVersion);
    }

    /// <summary>
    /// 判断给定版本是否是本服务器认可的 legacy 版本（含更早的历史版本）。
    /// </summary>
    /// <param name="protocolVersion">协议版本。</param>
    /// <returns>认可返回 true。</returns>
    public static bool IsKnownLegacyVersion(string protocolVersion)
    {
        return ContainsVersion(knownLegacyVersions, protocolVersion);
    }

    /// <summary>
    /// 按“客户端如何打开”判定请求所属的协议代际：规范要求 dual-era 服务端据此分流——
    /// 带 modern 每请求元数据（或 modern 版本头）的请求按无状态语义服务，
    /// <c>initialize</c> 请求则进入 legacy 语义。
    /// </summary>
    /// <param name="headerVersion">请求头 <c>MCP-Protocol-Version</c> 的值（可为 null）。</param>
    /// <param name="metaVersion">请求体 <c>_meta</c> 中声明的协议版本（可为 null）。</param>
    /// <param name="method">请求体 <c>method</c>。</param>
    /// <returns>协议代际；版本头非空且完全无法识别时返回 <see cref="McpProtocolEra.Unknown"/>。</returns>
    public static McpProtocolEra DetectProtocolEra(string headerVersion, string metaVersion, string method)
    {
        // initialize 只可能来自 legacy 客户端：modern 已移除握手，改为 server/discover。
        if (string.Equals(method, MethodInitialize, StringComparison.Ordinal))
        {
            return McpProtocolEra.Legacy;
        }

        // 每请求元数据是 modern 的打开方式，优先级最高。
        if (!string.IsNullOrEmpty(metaVersion))
        {
            return McpProtocolEra.Modern;
        }

        if (!string.IsNullOrEmpty(headerVersion))
        {
            if (IsSupportedVersion(headerVersion))
            {
                return McpProtocolEra.Modern;
            }

            return IsKnownLegacyVersion(headerVersion) ? McpProtocolEra.Legacy : McpProtocolEra.Unknown;
        }

        // 既无 _meta 也无版本头：按 legacy 宽容处理（规范允许服务端把缺失的头按 2025-03-26 处理）。
        return McpProtocolEra.Legacy;
    }

    /// <summary>
    /// 协商 legacy 协议版本：客户端请求的版本在支持清单内时按规范回同一版本，
    /// 否则（未声明，或为更早的历史版本）回本服务器支持的最高 legacy 版本。
    /// </summary>
    /// <param name="requested">客户端在 <c>initialize</c> 中请求的版本（可为 null）。</param>
    /// <returns>协商结果。</returns>
    public static string NegotiateLegacyVersion(string requested)
    {
        return IsSupportedLegacyVersion(requested) ? requested : supportedLegacyVersions[0];
    }

    /// <summary>
    /// 组装本服务器支持的全部协议版本（modern 在前，legacy 在后）。
    /// </summary>
    /// <returns>版本清单。</returns>
    private static string[] CreateAllSupportedVersions()
    {
        List<string> versions = new List<string>(supportedVersions);
        versions.AddRange(supportedLegacyVersions);
        return versions.ToArray();
    }

    /// <summary>
    /// 判断版本清单是否包含给定版本。
    /// </summary>
    /// <param name="versions">版本清单。</param>
    /// <param name="protocolVersion">协议版本。</param>
    /// <returns>包含返回 true。</returns>
    private static bool ContainsVersion(string[] versions, string protocolVersion)
    {
        if (string.IsNullOrEmpty(protocolVersion))
        {
            return false;
        }

        foreach (string version in versions)
        {
            if (string.Equals(version, protocolVersion, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 判断是否支持给定协议版本。
    /// </summary>
    /// <param name="protocolVersion">协议版本。</param>
    /// <returns>支持时返回 true。</returns>
    public static bool IsSupportedVersion(string protocolVersion)
    {
        if (string.IsNullOrEmpty(protocolVersion))
        {
            return false;
        }

        foreach (string version in supportedVersions)
        {
            if (string.Equals(version, protocolVersion, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 从请求的 <c>_meta</c> 中读取协议版本。
    /// </summary>
    /// <param name="meta">请求参数中的 <c>_meta</c> 对象。</param>
    /// <returns>协议版本；未声明时返回 null。</returns>
    public static string ReadProtocolVersion(IDictionary<string, object> meta)
    {
        object value;
        if (meta == null || !meta.TryGetValue(MetaProtocolVersion, out value) || value == null)
        {
            return null;
        }

        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 构造 <c>UnsupportedProtocolVersionError</c>（错误码 -32022）的 error 对象。
    /// </summary>
    /// <param name="requested">客户端请求的协议版本。</param>
    /// <returns>error 对象。</returns>
    public static IDictionary<string, object> CreateUnsupportedVersionError(string requested)
    {
        return new Dictionary<string, object>
        {
            { "code", ErrorUnsupportedProtocolVersion },
            { "message", "Unsupported protocol version" },
            {
                "data", new Dictionary<string, object>
                {
                    // 一律回带服务端支持的全部版本（modern + legacy），便于旧版客户端自行选择。
                    { "supported", allSupportedVersions },
                    { "requested", requested },
                }
            },
        };
    }

    /// <summary>
    /// 构造 <c>HeaderMismatchError</c>（错误码 -32020）的 error 对象。
    /// </summary>
    /// <param name="message">错误说明。</param>
    /// <returns>error 对象。</returns>
    public static IDictionary<string, object> CreateHeaderMismatchError(string message)
    {
        return new Dictionary<string, object>
        {
            { "code", ErrorHeaderMismatch },
            { "message", string.IsNullOrEmpty(message) ? "Header mismatch" : message },
        };
    }

    /// <summary>
    /// 校验 <c>MCP-Protocol-Version</c> 请求头：必填，且必须与请求体 <c>_meta</c> 中声明的协议版本一致。
    /// </summary>
    /// <param name="headerVersion">请求头中的协议版本。</param>
    /// <param name="metaVersion">请求体 <c>_meta</c> 中的协议版本。</param>
    /// <returns>通过返回 null；否则返回 <c>HeaderMismatch</c> 的错误说明。</returns>
    public static string CheckProtocolVersionHeader(string headerVersion, string metaVersion)
    {
        if (string.IsNullOrEmpty(headerVersion))
        {
            return "Header mismatch: missing " + ProtocolVersionHeader + " header.";
        }

        if (!string.Equals(headerVersion, metaVersion, StringComparison.Ordinal))
        {
            return "Header mismatch: " + ProtocolVersionHeader + " header value '" + headerVersion
                + "' does not match body value '" + (metaVersion ?? string.Empty) + "'.";
        }

        return null;
    }

    /// <summary>
    /// 校验 <c>Mcp-Method</c> 请求头：必填，且必须与请求体 <c>method</c> 一致。
    /// </summary>
    /// <param name="headerMethod">请求头中的方法名。</param>
    /// <param name="bodyMethod">请求体中的方法名。</param>
    /// <returns>通过返回 null；否则返回 <c>HeaderMismatch</c> 的错误说明。</returns>
    public static string CheckMethodHeader(string headerMethod, string bodyMethod)
    {
        if (string.IsNullOrEmpty(headerMethod))
        {
            return "Header mismatch: missing " + MethodHeader + " header.";
        }

        if (!string.Equals(headerMethod, bodyMethod, StringComparison.Ordinal))
        {
            return "Header mismatch: " + MethodHeader + " header value '" + headerMethod
                + "' does not match body value '" + (bodyMethod ?? string.Empty) + "'.";
        }

        return null;
    }

    /// <summary>
    /// 校验 <c>Mcp-Name</c> 请求头：必填，且必须与请求体 <c>params.name</c> 一致。
    /// </summary>
    /// <param name="headerName">请求头中的名字（调用方须先经 <see cref="DecodeHeaderValue"/> 解码）。</param>
    /// <param name="bodyName">请求体中的名字。</param>
    /// <returns>通过返回 null；否则返回 <c>HeaderMismatch</c> 的错误说明。</returns>
    public static string CheckNameHeader(string headerName, string bodyName)
    {
        if (string.IsNullOrEmpty(headerName))
        {
            return "Header mismatch: missing " + NameHeader + " header.";
        }

        if (!string.Equals(headerName, bodyName, StringComparison.Ordinal))
        {
            return "Header mismatch: " + NameHeader + " header value '" + headerName
                + "' does not match body value '" + (bodyName ?? string.Empty) + "'.";
        }

        return null;
    }

    /// <summary>
    /// 解码请求头中的 Base64 哨兵值（<c>=?base64?…?=</c>），用于承载非 ASCII 或含控制字符的名字。
    /// </summary>
    /// <param name="value">头值。</param>
    /// <returns>解码后的值；非哨兵形式或解码失败时原样返回。</returns>
    public static string DecodeHeaderValue(string value)
    {
        if (string.IsNullOrEmpty(value)
            || !value.StartsWith(Base64Prefix, StringComparison.Ordinal)
            || !value.EndsWith(Base64Suffix, StringComparison.Ordinal)
            || value.Length < Base64Prefix.Length + Base64Suffix.Length)
        {
            return value;
        }

        string encoded = value.Substring(Base64Prefix.Length, value.Length - Base64Prefix.Length - Base64Suffix.Length);
        try
        {
            return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
        }
        catch (FormatException)
        {
            return value;
        }
    }

    /// <summary>
    /// 处理 <c>server/discover</c> 请求：回执支持的协议版本、能力与服务器身份。
    /// </summary>
    /// <returns>发现结果。</returns>
    public object Discover()
    {
        Dictionary<string, object> result = new Dictionary<string, object>
        {
            { "resultType", ResultTypeComplete },
            { "supportedVersions", supportedVersions },
            {
                "capabilities", new Dictionary<string, object>
                {
                    { "tools", new Dictionary<string, object>() },
                }
            },
            { "instructions", CurrentInstructions },
            { "ttlMs", ListTtlMs },
            { "cacheScope", ListCacheScope },
        };

        return WithServerInfo(result);
    }

    /// <summary>
    /// 处理 <c>tools/list</c> 请求：向客户端发布可用的工具清单。
    /// </summary>
    /// <returns>工具清单。</returns>
    public object ToolsList()
    {
        Dictionary<string, object> result = new Dictionary<string, object>
        {
            { "resultType", ResultTypeComplete },
            { "tools", CreateToolDefinitions() },
            { "ttlMs", ListTtlMs },
            { "cacheScope", ListCacheScope },
        };

        return WithServerInfo(result);
    }

    /// <summary>
    /// 处理 <c>tools/call</c> 请求：按名字执行工具，并把结果以文本内容回给客户端。
    /// </summary>
    /// <param name="name">工具名。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果。</returns>
    public object CallTool(string name, IDictionary<string, object> arguments)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        object result = null;
        Exception error = null;
        try
        {
            // 内置工具只在端点发布它们时可用：只投放扩展工具的端点（如设计器的 /designmcp）
            // 不应能调到未在清单里发布的内置工具。
            result = includeBuiltInTools ? CallBuiltInTool(name, arguments) : null;
            if (result == null)
            {
                result = CallToolProvider(name, arguments);
            }

            // 结果身份统一由端点回填：扩展工具只产出文本，不接触 _meta。
            return ApplyServerInfo(result);
        }
        catch (Exception ex)
        {
            error = ex;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            WriteCallToolAudit(name, arguments, stopwatch.ElapsedMilliseconds, error);
        }
    }

    /// <summary>
    /// 写 AI 工具调用的审核日志
    /// </summary>
    /// <param name="name"></param>
    /// <param name="arguments"></param>
    /// <param name="elapsedMs"></param>
    /// <param name="error"></param>
    private static void WriteCallToolAudit(string name, IDictionary<string, object> arguments, long elapsedMs, Exception error)
    {
        try
        {
            string detail = $"Tool={name}; Arguments={SummarizeArguments(arguments)}; DurationMs={elapsedMs}; Error={(error == null ? String.Empty : error.Message)}";
            Log.GetLogger(typeof(McpServer)).Audit(AuditEntry.ForEvent(AuditCategory.AiCall, AuditAction.AiCall,
                error == null ? AuditResult.Success : AuditResult.Failure, AuditClient.Mcp, "Mcp", elapsedMs, detail,
                "Tool", name));
        }
        catch
        {
            // 审核日志写入失败不影响工具调用
        }
    }

    /// <summary>
    /// 摘要工具参数（截断并避免输出完整敏感值）
    /// </summary>
    /// <param name="arguments"></param>
    /// <returns></returns>
    private static string SummarizeArguments(IDictionary<string, object> arguments)
    {
        if (arguments == null || arguments.Count == 0)
        {
            return String.Empty;
        }

        StringBuilder builder = new StringBuilder();
        foreach (KeyValuePair<string, object> pair in arguments)
        {
            if (builder.Length > 0)
            {
                builder.Append("; ");
            }

            string value = pair.Value == null ? "null" : pair.Value.ToString();
            if (value.Length > 80)
            {
                value = value.Substring(0, 80) + "...";
            }
            builder.Append(pair.Key).Append('=').Append(value);
            if (builder.Length > 400)
            {
                builder.Append("...");
                break;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// 执行内置工具（<c>echo</c> / <c>whoami</c> 与元数据、记录数据工具）。
    /// </summary>
    /// <param name="name">工具名。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果；名字不是内置工具时返回 null，由端点继续分派给扩展工具集。</returns>
    private object CallBuiltInTool(string name, IDictionary<string, object> arguments)
    {
        switch (name)
        {
            case ToolEcho:
                return TextResult(ReadText(arguments, "text"));

            case ToolWhoAmI:
                return TextResult(DescribeCurrentIdentity());

            case ToolListEntities:
                return TextResult(McpMetadataTools.ListEntities(ReadText(arguments, ArgumentCategory)));

            case ToolGetEntitySchema:
                string shortKey = ReadText(arguments, ArgumentEntityName);
                return string.IsNullOrWhiteSpace(shortKey)
                    ? TextResult("缺少参数 entity_name：请提供表单/实体短键（list_entities 返回的 name）。", true)
                    : TextResult(McpMetadataTools.GetEntitySchema(shortKey));

            case ToolSearchMetadata:
                string keyword = ReadText(arguments, ArgumentKeyword);
                return string.IsNullOrWhiteSpace(keyword)
                    ? TextResult("缺少参数 keyword：请提供搜索关键词。", true)
                    : TextResult(McpMetadataTools.SearchMetadata(keyword));

            case ToolQueryRecords:
                return McpRecordTools.QueryRecords(arguments);

            case ToolGetRecord:
                return McpRecordTools.GetRecord(arguments);

            case ToolAggregateRecords:
                return McpRecordTools.AggregateRecords(arguments);

            default:
                return null;
        }
    }

    /// <summary>
    /// 把工具调用交给扩展工具集：按传入顺序询问，第一个认得的提供者给出结果。
    /// </summary>
    /// <param name="name">工具名。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果；没有提供者认得该工具时返回未知工具的文本结果。</returns>
    private object CallToolProvider(string name, IDictionary<string, object> arguments)
    {
        foreach (IMcpToolProvider provider in toolProviders)
        {
            string text;
            bool isError;
            if (provider.TryCall(name, arguments, out text, out isError))
            {
                return TextResult(text, isError);
            }
        }

        return TextResult("Unknown tool: " + name, true);
    }

    #region legacy（2025-11-25 及更早）语义

    /// <summary>
    /// 处理 legacy 的 <c>initialize</c> 握手：回执协商后的协议版本、能力与服务器身份。
    /// <para>
    /// legacy 结果不含 modern 的 <c>resultType</c>/<c>_meta</c> 字段，能力按 2025-06-18 的经典形态声明。
    /// 本服务器不下发 <c>Mcp-Session-Id</c>（规范中为可选），客户端因此无需在后续请求回带会话标识；
    /// 若客户端仍然回带，服务端不校验也不拒绝。
    /// </para>
    /// </summary>
    /// <param name="protocolVersion">协商后的协议版本。</param>
    /// <returns>握手结果。</returns>
    public object InitializeLegacy(string protocolVersion)
    {
        return new Dictionary<string, object>
        {
            { "protocolVersion", protocolVersion },
            {
                "capabilities", new Dictionary<string, object>
                {
                    {
                        "tools", new Dictionary<string, object>
                        {
                            { "listChanged", false },
                        }
                    },
                }
            },
            { "serverInfo", CreateServerInfo() },
            { "instructions", CurrentInstructions },
        };
    }

    /// <summary>
    /// 处理 legacy 的 <c>ping</c>：按规范回空结果。
    /// </summary>
    /// <returns>空结果。</returns>
    public object PingLegacy()
    {
        return new Dictionary<string, object>();
    }

    /// <summary>
    /// 处理 legacy 的 <c>tools/list</c>：在 modern 结果的基础上裁掉 modern 专有字段。
    /// </summary>
    /// <returns>工具清单。</returns>
    public object ToolsListLegacy()
    {
        return ProjectLegacyResult(ToolsList());
    }

    /// <summary>
    /// 处理 legacy 的 <c>tools/call</c>：在 modern 结果的基础上裁掉 modern 专有字段。
    /// </summary>
    /// <param name="name">工具名。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果。</returns>
    public object CallToolLegacy(string name, IDictionary<string, object> arguments)
    {
        return ProjectLegacyResult(CallTool(name, arguments));
    }

    /// <summary>
    /// 就地裁掉 modern 专有字段（<c>resultType</c>、<c>ttlMs</c>、<c>cacheScope</c>、<c>_meta</c>），
    /// 使结果符合 2025-11-25 及更早版本的结果结构。
    /// </summary>
    /// <param name="result">modern 结果。</param>
    /// <returns>裁剪后的结果（非字典时原样返回）。</returns>
    private static object ProjectLegacyResult(object result)
    {
        IDictionary<string, object> map = result as IDictionary<string, object>;
        if (map == null)
        {
            return result;
        }

        map.Remove("resultType");
        map.Remove("ttlMs");
        map.Remove("cacheScope");
        map.Remove("_meta");
        return map;
    }

    #endregion

    /// <summary>
    /// 描述当前注入的平台登录身份。
    /// </summary>
    /// <returns>身份描述文本。</returns>
    private static string DescribeCurrentIdentity()
    {
        Principal principal = Principal.Current;
        if (principal == null || principal.Identity == null || principal.Identity.Id.IsEmpty)
        {
            return "未认证";
        }

        Identity identity = principal.Identity;
        return "loginName=" + (identity.LoginName ?? string.Empty)
            + "; identityId=" + identity.Id
            + "; client=" + (identity.Client == null ? string.Empty : identity.Client.Key)
            + "; authenticated=" + identity.IsAuthenticated.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 工具清单：内置工具（仅当端点发布它们时）在前、扩展工具集在后；同名者只发布一次（内置与先出现者优先）。
    /// </summary>
    /// <returns>工具定义数组。</returns>
    private object[] CreateToolDefinitions()
    {
        List<object> tools = new List<object>();
        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);

        if (includeBuiltInTools)
        {
            foreach (object definition in CreateBuiltInToolDefinitions())
            {
                AddToolDefinition(tools, names, definition);
            }
        }

        foreach (IMcpToolProvider provider in toolProviders)
        {
            foreach (object definition in provider.CreateToolDefinitions())
            {
                AddToolDefinition(tools, names, definition);
            }
        }

        return tools.ToArray();
    }

    /// <summary>
    /// 追加一条工具定义：名字缺失或与已发布工具重名时跳过（内置与先出现的扩展工具优先）。
    /// </summary>
    /// <param name="tools">已收集的工具定义。</param>
    /// <param name="names">已占用的工具名。</param>
    /// <param name="definition">工具定义。</param>
    private static void AddToolDefinition(List<object> tools, HashSet<string> names, object definition)
    {
        IDictionary<string, object> map = definition as IDictionary<string, object>;
        object name;
        if (map == null || !map.TryGetValue("name", out name) || name == null)
        {
            return;
        }

        if (names.Add(Convert.ToString(name, CultureInfo.InvariantCulture)))
        {
            tools.Add(definition);
        }
    }

    /// <summary>
    /// 内置工具清单定义。顺序固定，便于客户端缓存与提示词缓存命中。
    /// </summary>
    /// <returns>工具定义数组。</returns>
    private static object[] CreateBuiltInToolDefinitions()
    {
        return new object[]
        {
            new Dictionary<string, object>
            {
                { "name", ToolEcho },
                { "description", "把给定的文本原样返回。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "text", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "要回显的文本" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "text" } },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolWhoAmI },
                { "description", "返回当前 MCP 调用所注入的平台登录身份（用于验证令牌到身份注入的链路）。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        { "properties", new Dictionary<string, object>() },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolListEntities },
                { "description", "列出当前登录身份可访问（具备查询操作权限）的表单/实体；可用 category 按模块分类筛选。返回的 name 为短键（可直接作为 get_entity_schema 的 entity_name），不含真实表名。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "category", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "可选的模块分类名（模块的显示名），为空表示不限" },
                                    }
                                },
                            }
                        },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolGetEntitySchema },
                { "description", "获取指定表单/实体的详细元数据：字段列表（短键、类型、是否必填、描述、枚举值）、主键、表描述与查询操作。字段的引用关系以 references 数组给出：kind 为 sicite（引用单表）/ bicite（引用多表，多态）/ intcite（引用字典），role 为 id（存放目标行主键）/ target（存放目标表 Sn，仅 bicite）。单表引用（sicite / intcite）给出单值 entity（目标实体短键）；多表引用（bicite）给出 entities（人工点选的目标实体短键）、targetTags（目标标签短键）与 targetCount（目标总数）：由标签圈定的目标不逐一展开，只看标签短键与总数。所有名称均以短键表示，不含真实表名/列名。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "entity_name", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "表单/实体短键（list_entities 返回的 name）" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "entity_name" } },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolSearchMetadata },
                { "description", "按关键词搜索当前登录身份可访问的表单/实体、字段、查询操作、所属模块与实体标签，用于快速定位相关数据。关键词只匹配对外可见的信息（短键、显示名、描述），结果中的名称均为短键。命中来源分别标注：entityMatched（实体自身）、moduleMatched（所属模块，模块短键见 module）、tagMatched（实体标签，命中的标签短键见 matchedTags）。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "keyword", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "搜索关键词（匹配短键、显示名与描述）" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "keyword" } },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolQueryRecords },
                { "description", "按条件查询记录列表：返回记录数组、总条数与分页信息。entity_name 为表单/实体短键（list_entities 返回的 name），operation 为查询操作短键（省略时取该表上的默认查询操作，可用操作见 get_entity_schema 的 queryOperations），filter 为结构化条件，sort 为结构化排序，fields 为要返回的字段短键（省略时返回该操作的全部可读字段）。filter 只认字段短键：叶子 {\"field\":\"字段短键\",\"op\":\"eq|ne|gt|ge|lt|le|in|nin|like|between\",\"value\":值}（in/nin 为数组、between 为起止二元数组、like 的 value 即匹配模式如 %成都%），逻辑节点 {\"logic\":\"and|or|not\",\"conditions\":[...]}（not 只接受一个子条件），顶层也可直接给条件数组（默认 and）；另有逃生写法 {\"op\":\"raw\",\"expression\":\"${字段短键} > 100\"}（表达式里的字段引用同样写 ${短键}）。记录字段一律以短键返回，不含真实表名/列名。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "entity_name", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "表单/实体短键（list_entities 返回的 name）" },
                                    }
                                },
                                {
                                    "operation", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "可选的查询操作短键，省略时取该表上的默认查询操作" },
                                    }
                                },
                                {
                                    "filter", new Dictionary<string, object>
                                    {
                                        { "type", "object" },
                                        { "description", "结构化过滤条件（字段只认短键）：叶子 {\"field\":\"字段短键\",\"op\":\"eq|ne|gt|ge|lt|le|in|nin|like|between\",\"value\":值}、逻辑节点 {\"logic\":\"and|or|not\",\"conditions\":[...]}、或条件数组（默认 and）；raw 写法 {\"op\":\"raw\",\"expression\":\"${字段短键} > 100\"}" },
                                    }
                                },
                                {
                                    "page", new Dictionary<string, object>
                                    {
                                        { "type", "integer" },
                                        { "description", "页码，从 1 起，默认 1" },
                                    }
                                },
                                {
                                    "page_size", new Dictionary<string, object>
                                    {
                                        { "type", "integer" },
                                        { "description", "每页记录数，默认 50，最大 500" },
                                    }
                                },
                                {
                                    "sort", new Dictionary<string, object>
                                    {
                                        { "type", "array" },
                                        { "description", "排序：[{\"field\":\"字段短键\",\"direction\":\"asc|desc\"}]，数组顺序即优先级；省略时不指定排序" },
                                    }
                                },
                                {
                                    "fields", new Dictionary<string, object>
                                    {
                                        { "type", "array" },
                                        { "description", "要返回的字段短键数组，省略时返回该操作的全部可读字段" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "entity_name" } },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolGetRecord },
                { "description", "获取单条记录详情：entity_name 为表单/实体短键，operation 为查询操作短键（省略时取默认查询操作），record_id 为记录主键（query_records 返回记录中主键字段的值）。返回记录的完整可读字段（以短键表示），并校验记录落在该查询操作的数据范围内。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "entity_name", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "表单/实体短键（list_entities 返回的 name）" },
                                    }
                                },
                                {
                                    "operation", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "可选的查询操作短键，省略时取该表上的默认查询操作" },
                                    }
                                },
                                {
                                    "record_id", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "记录主键（query_records 返回记录中主键字段的值）" },
                                    }
                                },
                                {
                                    "fields", new Dictionary<string, object>
                                    {
                                        { "type", "array" },
                                        { "description", "要返回的字段短键数组，省略时返回该操作的全部可读字段" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "entity_name", "record_id" } },
                    }
                },
            },
            new Dictionary<string, object>
            {
                { "name", ToolAggregateRecords },
                { "description", "执行简单聚合（求和、计数、平均、最小、最大）：entity_name 为表单/实体短键，operation 为查询操作短键（省略时取默认查询操作），filter 为结构化条件（同 query_records），metrics 为聚合指标 [{\"field\":\"字段短键\",\"op\":\"sum|avg|min|max\"},{\"op\":\"count\"}]（count 不需 field，省略 metrics 时默认 count），group_by 为分组字段短键或其数组（省略时不分组，返回单行）。结果在 groups 数组中返回，键为分组字段短键与指标名（count 或 指标_字段短键）；字段标识只认短键且必须在查询操作的可读字段范围内。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "entity_name", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "表单/实体短键（list_entities 返回的 name）" },
                                    }
                                },
                                {
                                    "operation", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "description", "可选的查询操作短键，省略时取该表上的默认查询操作" },
                                    }
                                },
                                {
                                    "filter", new Dictionary<string, object>
                                    {
                                        { "type", "object" },
                                        { "description", "结构化过滤条件，契约同 query_records（字段只认短键）" },
                                    }
                                },
                                {
                                    "group_by", new Dictionary<string, object>
                                    {
                                        { "type", "array" },
                                        { "description", "分组字段短键或其数组，省略时不分组" },
                                    }
                                },
                                {
                                    "metrics", new Dictionary<string, object>
                                    {
                                        { "type", "array" },
                                        { "description", "聚合指标：[{\"field\":\"字段短键\",\"op\":\"sum|avg|min|max\"},{\"op\":\"count\"}]，省略时默认 count" },
                                    }
                                },
                            }
                        },
                        { "required", new object[] { "entity_name" } },
                    }
                },
            },
        };
    }

    /// <summary>
    /// 把 JSON 写作过程转成文本（不转义非 ASCII 字符，便于中文可读）。
    /// </summary>
    /// <param name="write">写作过程。</param>
    /// <returns>JSON 文本。</returns>
    internal static string WriteJson(Action<Utf8JsonWriter> write)
    {
        JsonWriterOptions options = new JsonWriterOptions
        {
            Indented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        using (MemoryStream stream = new MemoryStream())
        {
            using (Utf8JsonWriter writer = new Utf8JsonWriter(stream, options))
            {
                write(writer);
                writer.Flush();
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }

    /// <summary>
    /// 按名取字符串参数。
    /// </summary>
    /// <param name="arguments">工具入参。</param>
    /// <param name="key">参数名。</param>
    /// <returns>参数值。</returns>
    internal static string ReadText(IDictionary<string, object> arguments, string key)
    {
        if (arguments == null)
        {
            return null;
        }

        object value;
        if (!arguments.TryGetValue(key, out value) || value == null)
        {
            return null;
        }

        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 把文本包成 MCP 的工具结果内容。
    /// <para>
    /// 不含 <c>_meta.serverInfo</c>：端点身份由 <see cref="ApplyServerInfo"/> 在结果出口统一回填，
    /// 因此本方法可保持静态（供记录数据、元数据工具在无端点实例的语境里构造结果）。
    /// </para>
    /// </summary>
    /// <param name="text">文本。</param>
    /// <param name="isError">是否错误。</param>
    /// <returns>工具结果。</returns>
    internal static object TextResult(string text, bool isError = false)
    {
        Dictionary<string, object> result = new Dictionary<string, object>
        {
            { "resultType", ResultTypeComplete },
            {
                "content", new object[]
                {
                    new Dictionary<string, object>
                    {
                        { "type", "text" },
                        { "text", text ?? string.Empty },
                    },
                }
            },
        };

        if (isError)
        {
            result["isError"] = true;
        }

        return result;
    }

    /// <summary>
    /// 以本端点的身份回填结果中的 <c>_meta.serverInfo</c>（规范建议每个结果都自报身份）。
    /// </summary>
    /// <param name="result">结果对象。</param>
    /// <returns>同一结果对象。</returns>
    private object ApplyServerInfo(object result)
    {
        IDictionary<string, object> map = result as IDictionary<string, object>;
        if (map != null)
        {
            map["_meta"] = new Dictionary<string, object>
            {
                { MetaServerInfo, CreateServerInfo() },
            };
        }

        return result;
    }

    /// <summary>
    /// 本端点的服务器名称：扩展工具集自报者优先，都未自报时用默认 <see cref="ServerName"/>。
    /// </summary>
    private string CurrentServerName
    {
        get { return FirstProviderText(provider => provider.ServerName) ?? ServerName; }
    }

    /// <summary>
    /// 本端点的服务器版本：扩展工具集自报者优先，都未自报时用默认 <see cref="ServerVersion"/>。
    /// </summary>
    private string CurrentServerVersion
    {
        get { return FirstProviderText(provider => provider.ServerVersion) ?? ServerVersion; }
    }

    /// <summary>
    /// 本端点的说明文本：扩展工具集自报者优先，都未自报时用默认 <see cref="Instructions"/>。
    /// </summary>
    private string CurrentInstructions
    {
        get { return FirstProviderText(provider => provider.Instructions) ?? Instructions; }
    }

    /// <summary>
    /// 取扩展工具集自报的第一段非空文本。
    /// </summary>
    /// <param name="selector">取值函数。</param>
    /// <returns>第一段非空文本；都没有时返回 null。</returns>
    private string FirstProviderText(Func<IMcpToolProvider, string> selector)
    {
        foreach (IMcpToolProvider provider in toolProviders)
        {
            string value = selector(provider);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>
    /// 构造服务器身份对象（<c>serverInfo</c>）。
    /// </summary>
    /// <returns>服务器身份。</returns>
    private IDictionary<string, object> CreateServerInfo()
    {
        return new Dictionary<string, object>
        {
            { "name", CurrentServerName },
            { "version", CurrentServerVersion },
        };
    }

    /// <summary>
    /// 给结果补上 <c>_meta</c> 中的服务器身份（规范建议每个结果都自报身份）。
    /// </summary>
    /// <param name="result">结果对象。</param>
    /// <returns>同一结果对象。</returns>
    private IDictionary<string, object> WithServerInfo(Dictionary<string, object> result)
    {
        result["_meta"] = new Dictionary<string, object>
        {
            { MetaServerInfo, CreateServerInfo() },
        };

        return result;
    }
}

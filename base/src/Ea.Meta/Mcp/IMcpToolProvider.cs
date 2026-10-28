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

using System.Collections.Generic;

namespace Ea.Mcp;

/// <summary>
/// MCP 端点的工具集扩展点：让 <see cref="McpServer"/> 之外的组件（如设计器）向端点投放自己的工具。
/// <para>
/// 与 <see cref="McpServer"/> 的分工：<see cref="McpServer"/> 负责协议协商、header 校验、RPC 分派、
/// 工具清单发布与结果包装；本接口的实现只负责“工具定义 + 工具调用”两件事，并且只能产出<b>文本结果</b>——
/// 结果对象（content/isError/resultType 与 <c>_meta.serverInfo</c>）一律由 <see cref="McpServer"/>
/// 统一构造，因此实现方无需（也无法）触碰端点的结果结构。
/// </para>
/// <para>
/// 端点身份（<c>serverInfo</c> 与 <c>instructions</c>）同样由本接口自报：端点创建时传入的扩展工具集
/// 中第一个提供了非空身份的提供者生效，都没有提供时沿用 <see cref="McpServer"/> 的默认身份。
/// </para>
/// <para>
/// 工具名在全端点内必须唯一：与内置工具（<see cref="McpServer.ToolEcho"/> 等）或先出现的扩展工具同名者
/// 不会被发布（内置优先，便于后续扩展点演进时保持向后兼容）。
/// </para>
/// </summary>
public interface IMcpToolProvider
{
    /// <summary>
    /// 服务器名称（向客户端标识用）；为空表示沿用端点默认名称。
    /// </summary>
    string ServerName { get; }

    /// <summary>
    /// 服务器版本（向客户端标识用）；为空表示沿用端点默认版本。
    /// </summary>
    string ServerVersion { get; }

    /// <summary>
    /// 服务器说明文本（<c>server/discover</c> 与 legacy 的 <c>initialize</c> 都会回带）；为空表示沿用端点默认说明。
    /// </summary>
    string Instructions { get; }

    /// <summary>
    /// 创建工具定义清单，每项为含 <c>name</c> / <c>description</c> / <c>inputSchema</c> 的字典，
    /// 结构与 <see cref="McpServer"/> 的内置工具定义一致。
    /// </summary>
    /// <returns>工具定义数组（无工具时返回空数组）。</returns>
    object[] CreateToolDefinitions();

    /// <summary>
    /// 调用指定工具。
    /// </summary>
    /// <param name="name">工具名。</param>
    /// <param name="arguments">工具入参（可能为 null）。</param>
    /// <param name="text">工具结果文本（<paramref name="name"/> 不是本提供者的工具时忽略）。</param>
    /// <param name="isError">结果是否表示错误。</param>
    /// <returns>本提供者认得该工具并已给出结果时返回 true；否则返回 false，由端点继续分派或回未知工具。</returns>
    bool TryCall(string name, IDictionary<string, object> arguments, out string text, out bool isError);
}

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

using System.Threading.Tasks;
using Ea.Mcp;
using Ea.Web.Oauth21;
using Microsoft.AspNetCore.Mvc;

namespace Ea.Web.Mcp;

/// <summary>
/// 平台 MCP（Model Context Protocol）端点：<c>POST /mcp</c>。
/// <para>
/// 传输语义（Origin 校验、Bearer 认证与身份注入、报文解析、代际判定与请求头校验、错误码映射）
/// 全部由 <see cref="AbstractMcpController"/> 承担；本类型只声明路径并给出平台端点的工具集——
/// 默认 <see cref="McpServer"/>，即内置的 <c>echo</c> / <c>whoami</c> 与元数据、记录数据工具。
/// </para>
/// <para>
/// 设计器端点是另一个继承同一基类的独立端点（<c>/designmcp</c>），身份与工具集各不相同。
/// </para>
/// </summary>
[ApiController]
public sealed class McpController : AbstractMcpController
{
    /// <summary>
    /// 创建平台端点的 MCP 服务器（内置工具集 + 默认端点身份）。
    /// </summary>
    /// <returns>MCP 服务器。</returns>
    protected override McpServer CreateServer()
    {
        return new McpServer();
    }

    /// <summary>
    /// 处理 MCP 请求。
    /// </summary>
    [HttpPost(Oauth21WebConstant.McpPath)]
    public Task Post()
    {
        return HandlePostAsync();
    }

    /// <summary>
    /// 旧版（2025-11-25 及更早）客户端用于建立独立 SSE 流的 GET 入口：新版协议已移除该机制，按规范回 405。
    /// </summary>
    [HttpGet(Oauth21WebConstant.McpPath)]
    public void GetIndependentStream()
    {
        HandleGet();
    }

    /// <summary>
    /// 旧版（2025-11-25 及更早）客户端用于终止会话的 DELETE 入口：新版协议没有会话，按规范回 405。
    /// </summary>
    [HttpDelete(Oauth21WebConstant.McpPath)]
    public void DeleteSession()
    {
        HandleDelete();
    }
}

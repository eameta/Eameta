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

namespace Ea.Mcp;

/// <summary>
/// MCP 协议代际：规范把“每请求自带元数据”的版本称为 modern，把“以 <c>initialize</c> 建立会话”的版本称为 legacy。
/// <para>
/// 代际是<b>服务端</b>的属性、由客户端如何打开请求决定，而不是单个请求的性质；
/// 同时服务两类客户端的服务端称为 dual-era。
/// </para>
/// </summary>
public enum McpProtocolEra
{
    /// <summary>
    /// 无状态（modern）语义：请求自带协议版本与客户端信息，无握手、无会话。
    /// </summary>
    Modern,

    /// <summary>
    /// 以 <c>initialize</c> 建立会话的 legacy 语义（<c>2025-11-25</c> 及更早）。
    /// </summary>
    Legacy,

    /// <summary>
    /// 版本头非空但本服务器完全不认识：既不能按 modern 也不能按 legacy 服务，应回不支持版本错误。
    /// </summary>
    Unknown,
}

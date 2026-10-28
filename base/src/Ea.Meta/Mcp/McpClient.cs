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
using Ea.Authentication;

namespace Ea.Mcp;

/// <summary>
/// MCP 客户端。
/// <para>
/// MCP 工具调用所使用的会话客户端类型。基类 <see cref="AbstractClient"/> 会从类名推导出
/// <see cref="AbstractClient.Key"/> 为 <c>"Mcp"</c>，并参与 Identity 表的四元联合唯一
/// （登录账号 + 用户 + 客户端键 + 补充键），因此 MCP 会话与浏览器会话（PcBrowserClient）
/// 天然隔离、互不踢出。
/// </para>
/// <para>
/// 由 <see cref="ClientManager"/> 经 <c>kernel.Extension.CreateInstances&lt;IClient&gt;()</c>
/// 自动发现，无需手工登记。
/// </para>
/// </summary>
public sealed class McpClient : AbstractClient
{
}

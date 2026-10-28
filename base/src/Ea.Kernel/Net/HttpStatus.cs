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
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net;

/// <summary>
/// HTTP状态
/// </summary>
public enum HttpStatus
{
    /// <summary>
    /// 成功
    /// </summary>
    OK = 200,

    /// <summary>
    /// 错误请求
    /// </summary>
    /// <remarks>
    /// 通用的输入校验失败（如 JSON 格式错误）、必填参数缺失、参数类型不匹配。
    /// </remarks>
    BadRequest = 400,

    /// <summary>
    /// 未认证/未登录
    /// </summary>
    /// <remarks>
    /// 请求未携带 Token（身份票据），或 Token 已过期、无效。前端收到后应跳转到登录页。
    /// </remarks>
    Unauthorized = 401,

    /// <summary>
    /// 无权限/禁止访问
    /// </summary>
    /// <remarks>
    /// 用户已登录，但当前身份（角色/权限）没有访问该资源的资格。
    /// </remarks>
    Forbidden = 403,

    /// <summary>
    /// 资源未找到
    /// </summary>
    /// <remarks>
    /// 请求的 URL 路径不存在，或路径对应的具体数据记录在数据库中不存在。
    /// </remarks>
    NotFound = 404,

    /// <summary>
    /// 方法不允许
    /// </summary>
    /// <remarks>
    /// 请求使用了不被允许的 HTTP 方法（如 POST、GET、PUT、DELETE 等）。
    /// </remarks>
    MethodNotAllowed = 405,

    /// <summary>
    /// 资源冲突
    /// </summary>
    /// <remarks>
    /// 数据发生并发冲突（如乐观锁版本号不一致），或创建资源时唯一键重复（如“用户名已被占用”）。
    /// </remarks>
    Conflict = 409,

    /// <summary>
    /// 语义错误/业务校验失败
    /// </summary>
    /// <remarks>
    /// 请求格式正确，但业务逻辑校验不通过。例如：密码不符合复杂度、邮箱格式错误、库存不足。
    /// </remarks>
    UnprocessableEntity = 422,

    /// <summary>
    /// 请求过频
    /// </summary>
    /// <remarks>
    /// 触发限流（Rate Limiting），客户端被限制访问频率，通常需要配合 Retry-After 响应头使用。
    /// </remarks>
    TooManyRequests = 429,

    /// <summary>
    /// 服务器内部错误
    /// </summary>
    /// <remarks>
    /// 通用兜底异常。
    /// </remarks>
    InternalServerError = 500,

    /// <summary>
    /// 功能未实现
    /// </summary>
    NotImplemented = 501,

    /// <summary>
    /// 网关错误
    /// </summary>
    /// <remarks>
    /// 通常表示上游服务器不可用或返回了无效响应。
    /// </remarks>
    BadGateway = 502,

    /// <summary>
    /// 服务不可用
    /// </summary>
    /// <remarks>
    /// 服务器处于维护状态、压力过大无法处理请求。
    /// </remarks>
    ServiceUnavailable = 503,

    /// <summary>
    /// 网关超时
    /// </summary>
    /// <remarks>
    /// 网关等待上游服务器响应超时（如数据库慢 SQL 执行超过 30 秒）。
    /// </remarks>
    GatewayTimeout = 504
}

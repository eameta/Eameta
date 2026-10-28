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

namespace Ea.AI;

/// <summary>
/// 结构化查询条件异常。
/// 当结构化条件（JSON）不符合契约（缺少 field/op/value、未知字段、不支持的操作符、
/// 值类型不匹配、引用关联字段等），或无法转换为平台表达式时抛出。
/// 异常消息面向调用方（含 AI）可读，尽量给出可自我修正的提示，如可选字段列表、允许的取值。
/// </summary>
public sealed class StructuredConditionException : EaException
{
    /// <summary>
    /// 结构化查询条件异常
    /// </summary>
    /// <param name="message">错误描述</param>
    public StructuredConditionException(string message) : base(message)
    {
    }

    /// <summary>
    /// 结构化查询条件异常
    /// </summary>
    /// <param name="message">错误描述</param>
    /// <param name="innerException">内部异常</param>
    public StructuredConditionException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

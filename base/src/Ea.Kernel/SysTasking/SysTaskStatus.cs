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

namespace Ea.SysTasking;

/// <summary>
/// 
/// </summary>
public enum SysTaskStatus
{
    /// <summary>
    /// 已创建
    /// </summary>
    Created = 0,
    /// <summary>
    /// 待执行（按 NextRunTime 执行）
    /// </summary>
    Scheduled = 50,
    /// <summary>
    /// 执行中
    /// </summary>
    Processing = 100,
    /// <summary>
    /// 成功
    /// </summary>
    Success = 200,
    /// <summary>
    /// 重试中
    /// </summary>
    FailedRetrying = 300,
    /// <summary>
    /// 失败
    /// </summary>
    Dead = 400
}

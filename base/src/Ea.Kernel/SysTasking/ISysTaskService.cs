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
/// 任务服务，提供任务的创建、执行、查询等功能
/// </summary>
public interface ISysTaskService
{
    /// <summary>
    /// 创建任务，任务将被持久化，并等待执行
    /// </summary>
    /// <param name="runningContext">运行上下文</param>
    /// <param name="task">任务对象</param>
    void Create(IRunningContext runningContext, SysTaskInstance task);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <returns></returns>
    Task<SysTaskInstance> GetAsync(IRunningContext runningContext, Comb taskId);
}

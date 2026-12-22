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
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 系统任务处理器，用于在系统任务队列中执行预定义行为之外的内部任务。
/// </summary>
/// <remarks>
/// <para>
/// 实现类按类型的固定标识（<see cref="GuidAttribute"/>）自动发现，标识由
/// <c>Kernel.GetTypeId</c> 计算，与 <c>IFileStorage</c>、<c>BentitySpec</c> 等扩展点同一套约定，
/// 因此实现类必须标注固定的 <see cref="GuidAttribute"/>。
/// </para>
/// <para>
/// 任务表“任务类型”字段为空时按“预定义行为”执行；非空时按本接口的实现执行。
/// </para>
/// </remarks>
public interface ISysTaskHandler
{
    /// <summary>
    /// 执行任务。抛出异常表示执行失败，由系统任务的重试机制按“最大重试次数”处理。
    /// </summary>
    /// <param name="runningContext">运行上下文</param>
    /// <param name="task">任务实例（载荷由处理器自行解释）</param>
    /// <returns></returns>
    Task ExecuteAsync(IRunningContext runningContext, SysTaskInstance task);
}

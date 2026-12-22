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
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承触发器统一入口：先分析影响面，再决定延迟调度或同步回退
    /// </summary>
    internal static class RoleInheritTriggerHelper
    {
        /// <summary>
        /// 在变动发生前分析旧闭包的影响范围
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="changedRoles"></param>
        /// <returns></returns>
        public static RoleInheritImpact Analyze(IRunningContext runningContext, IEnumerable<DataKey> changedRoles)
        {
            List<DataKey> roles = changedRoles?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToList() ?? new List<DataKey>();
            if (roles.Count == 0)
            {
                return new RoleInheritImpact(Array.Empty<DataKey>(), false);
            }

            return new RoleInheritImpactAnalyzer().Analyze(runningContext, roles);
        }

        /// <summary>
        /// 优先登记 SysTask 延迟重算；不可用时同步执行局部失效
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="impact"></param>
        /// <param name="source"></param>
        public static void ScheduleOrApply(IRunningContext runningContext, RoleInheritImpact impact, string source)
        {
            ScheduleOrApply(runningContext, impact, source, null);
        }

        /// <summary>
        /// 优先登记 SysTask 延迟重算，并携带直接边变更；不可用时同步回退
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="impact"></param>
        /// <param name="source"></param>
        /// <param name="changes"></param>
        public static void ScheduleOrApply(IRunningContext runningContext, RoleInheritImpact impact, string source, IEnumerable<RoleInheritEdgeChange> changes)
        {
            if (impact == null || (impact.AffectedRoles.Count == 0 && !impact.IsFull))
            {
                return;
            }

            if (RoleInheritRecalculateScheduler.Schedule(runningContext, impact.AffectedRoles, impact.IsFull, source, changes))
            {
                return;
            }

            RoleInheritChangeProcessor.Apply(runningContext, impact.AffectedRoles, impact.IsFull, source);
        }
    }
}

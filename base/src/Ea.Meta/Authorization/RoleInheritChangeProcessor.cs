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
using System.Diagnostics;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承变动的统一处理：全量重建角色继承，按受影响角色局部失效用户角色
    /// </summary>
    public static class RoleInheritChangeProcessor
    {
        /// <summary>
        /// 默认的受影响用户上限；超过时退化为清空整张用户角色表
        /// </summary>
        public const int DEFAULT_MAX_AFFECTED_USERS = 5000;

        private static readonly ILogger Logger = Log.GetLogger(typeof(RoleInheritChangeProcessor));

        /// <summary>
        /// 同步处理一次角色继承变动（SysTask 不可用时的回退路径）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="changedRoles">修改前/后的 from/to 并集</param>
        /// <param name="source">变动来源，用于日志</param>
        public static void ApplySynchronously(IRunningContext runningContext, IEnumerable<DataKey> changedRoles, string source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            RoleInheritImpact impact = new RoleInheritImpactAnalyzer().Analyze(runningContext, changedRoles);
            Apply(runningContext, impact.AffectedRoles, impact.IsFull, source);
        }

        /// <summary>
        /// 执行全量角色继承重建 + 用户角色局部失效
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="affectedRoles">受影响角色集合</param>
        /// <param name="full">是否退化为全量失效</param>
        /// <param name="source">变动来源，用于日志</param>
        public static void Apply(IRunningContext runningContext, IReadOnlyCollection<DataKey> affectedRoles, bool full, string source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            IReadOnlyCollection<DataKey> roles = affectedRoles ?? Array.Empty<DataKey>();
            int affectedUsers = 0;

            if (!full && roles.Count > 0)
            {
                try
                {
                    affectedUsers = new UserRoleCalculator().CountUsersByRoles(runningContext, roles);
                    if (affectedUsers > DEFAULT_MAX_AFFECTED_USERS)
                    {
                        full = true;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warn($"统计受影响用户失败，退化为全量失效：{ex.Message}");
                    full = true;
                }
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            new RoleInheritCalculator().Calculate(runningContext);

            if (full || roles.Count == 0)
            {
                new UserRoleCalculator().ReleaseAll(runningContext);
            }
            else
            {
                new UserRoleCalculator().ReleaseByRoles(runningContext, roles);
            }

            stopwatch.Stop();
            Logger.Info($"角色继承重算 source={source} affectedRoles={roles.Count} affectedUsers={affectedUsers} full={full} elapsedMs={stopwatch.ElapsedMilliseconds}");
        }
    }
}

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
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Ea.Data;
using Ea.SysTasking;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承延迟重算任务：全量重建角色继承，并按受影响角色局部失效用户角色
    /// </summary>
    [GuidAttribute("A7F3C1D2-6B4E-4F8A-9C1D-2E5B7A9C0D31")]
    internal sealed class RoleInheritRecalculateSysTaskHandler : ISysTaskHandler
    {
        /// <summary>
        /// 载荷：受影响角色（Plain.Serialize(DataKey) 用分号分隔）
        /// </summary>
        public const string PAYLOAD_AFFECTED_ROLES = "AffectedRoles";

        /// <summary>
        /// 载荷：是否全量失效
        /// </summary>
        public const string PAYLOAD_FULL = "Full";

        /// <summary>
        /// 载荷：累计触发次数
        /// </summary>
        public const string PAYLOAD_TRIGGER_COUNT = "TriggerCount";

        /// <summary>
        /// 载荷：最近一次变动来源
        /// </summary>
        public const string PAYLOAD_SOURCE = "Source";

        /// <summary>
        /// 载荷：直接边变更（A/R|from|to，分号分隔）
        /// </summary>
        public const string PAYLOAD_CHANGED_EDGES = "ChangedEdges";

        private static readonly ILogger Logger = Log.GetLogger(typeof(RoleInheritRecalculateSysTaskHandler));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        public Task ExecuteAsync(IRunningContext runningContext, SysTaskInstance task)
        {
            bool full = GetBool(task, PAYLOAD_FULL);
            int triggerCount = GetInt32(task, PAYLOAD_TRIGGER_COUNT);
            string source = GetString(task, PAYLOAD_SOURCE) ?? "SysTask";
            IReadOnlyCollection<DataKey> affectedRoles = GetAffectedRoles(task);
            List<RoleInheritEdgeChange> changes = GetChanges(task);

            Stopwatch stopwatch = Stopwatch.StartNew();
            bool applied = false;
            if (!full && changes.Count > 0)
            {
                string owner = $"RoleInherit:{task.Id}";
                if (RoleInheritStateStore.TryAcquire(runningContext, owner, TimeSpan.FromMinutes(5)))
                {
                    try
                    {
                        int inserted = 0;
                        int removed = 0;
                        RoleInheritClosureService closure = new RoleInheritClosureService();
                        bool ok = changes.All(item => item.IsAdd)
                            ? closure.TryAddEdges(runningContext, changes, out inserted)
                            : closure.TryRemoveEdges(runningContext, changes, out removed, out inserted);
                        if (ok)
                        {
                            List<DataKey> releaseRoles = affectedRoles
                                .Concat(changes.SelectMany(item => new[] { item.From, item.To }))
                                .Where(item => !item.IsEmpty)
                                .Distinct()
                                .ToList();
                            if (releaseRoles.Count > 0)
                            {
                                new UserRoleCalculator().ReleaseByRoles(runningContext, releaseRoles);
                            }
                            else
                            {
                                new UserRoleCalculator().ReleaseAll(runningContext);
                            }
                            applied = true;
                            Logger.Info($"角色继承闭包增量完成 task={task.Id} source={source} edges={changes.Count} inserted={inserted} removed={removed} releaseRoles={releaseRoles.Count}");
                        }
                    }
                    finally
                    {
                        RoleInheritStateStore.ReleaseAndIncrement(runningContext, owner);
                    }
                }
            }

            if (!applied)
            {
                RoleInheritChangeProcessor.Apply(runningContext, affectedRoles, full || changes.Any(item => !item.IsAdd), source);
            }
            stopwatch.Stop();

            Logger.Info($"角色继承延迟重算完成 task={task.Id} source={source} triggers={triggerCount} affectedRoles={affectedRoles.Count} changes={changes.Count} full={full} elapsedMs={stopwatch.ElapsedMilliseconds}");
            return Task.CompletedTask;
        }

        /// <summary>
        /// 从载荷读取直接边变更
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private static List<RoleInheritEdgeChange> GetChanges(SysTaskInstance task)
        {
            List<RoleInheritEdgeChange> result = new List<RoleInheritEdgeChange>();
            string text = GetString(task, PAYLOAD_CHANGED_EDGES);
            if (string.IsNullOrEmpty(text))
            {
                return result;
            }

            foreach (string part in text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (RoleInheritEdgeChange.TryParse(part, out RoleInheritEdgeChange change))
                {
                    result.Add(change);
                }
            }
            return result;
        }

        /// <summary>
        /// 从载荷读取受影响角色
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private static IReadOnlyCollection<DataKey> GetAffectedRoles(SysTaskInstance task)
        {
            string text = GetString(task, PAYLOAD_AFFECTED_ROLES);
            if (string.IsNullOrEmpty(text))
            {
                return Array.Empty<DataKey>();
            }

            return text
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(Plain.DeserializeDataKey)
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static object GetValue(SysTaskInstance task, string key)
        {
            if (task.Payload == null || !task.Payload.Contains(key))
            {
                return null;
            }
            return task.Payload[key];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static bool GetBool(SysTaskInstance task, string key)
        {
            object value = GetValue(task, key);
            if (value is bool boolean)
            {
                return boolean;
            }
            return value is string text && Boolean.TryParse(text, out bool parsed) && parsed;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static int GetInt32(SysTaskInstance task, string key)
        {
            object value = GetValue(task, key);
            if (value is int int32)
            {
                return int32;
            }
            return value is string text && Int32.TryParse(text, out int parsed) ? parsed : 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string GetString(SysTaskInstance task, string key)
        {
            return GetValue(task, key) as string;
        }
    }
}

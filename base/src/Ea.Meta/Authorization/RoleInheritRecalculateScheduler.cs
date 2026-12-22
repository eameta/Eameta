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
using Ea.Data.Command;
using Ea.Expressive;
using Ea.SysTasking;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承延迟重算调度器：同一事务内多次触发只保留一个 SysTask，并把执行时间顺延到“最后一次触发 + 10 分钟”
    /// </summary>
    public static class RoleInheritRecalculateScheduler
    {
        /// <summary>
        /// 延迟分钟数
        /// </summary>
        public const int DELAY_MINUTES = 10;

        /// <summary>
        /// 延迟任务固定备注，用于去重
        /// </summary>
        public const string COMMENT = "角色继承重算";

        private const int DEFAULT_MAX_RETRY_COUNT = 5;

        private static readonly ILogger Logger = Log.GetLogger(typeof(RoleInheritRecalculateScheduler));

        /// <summary>
        /// 登记一次角色继承重算。已有未完成任务时顺延并合并影响范围；没有时创建新任务。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="affectedRoles">受影响角色集合</param>
        /// <param name="full">是否退化为全量失效</param>
        /// <param name="source">变动来源</param>
        /// <returns>是否成功登记；false 表示调用方应走同步回退</returns>
        public static bool Schedule(IRunningContext runningContext, IEnumerable<DataKey> affectedRoles, bool full, string source, IEnumerable<RoleInheritEdgeChange> changes = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (!BentitySpec.TryGetValid<SysTaskBentitySpec>(runningContext, out SysTaskBentitySpec specification))
            {
                Logger.Warn($"角色继承重算调度失败 source={source} reason=SysTaskSpecInvalid");
                return false;
            }

            ISysTaskService taskService;
            try
            {
                taskService = runningContext.Service<ISysTaskService>();
            }
            catch (Exception ex)
            {
                Logger.Warn($"角色继承重算调度失败 source={source} reason=SysTaskServiceNull：{ex.Message}");
                return false;
            }

            if (!runningContext.Kernel.TryGetTypeId(typeof(RoleInheritRecalculateSysTaskHandler), out Comb taskType))
            {
                Logger.Warn($"角色继承重算调度失败 source={source} reason=HandlerTypeIdEmpty");
                return false;
            }

            if (!SysTaskHandlerManager.GetInstance(runningContext.Kernel).TryGet(taskType, out _))
            {
                Logger.Warn($"角色继承重算调度失败 source={source} reason=HandlerNotRegistered taskType={taskType}");
                return false;
            }

            List<DataKey> roles = affectedRoles?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToList() ?? new List<DataKey>();
            DateTimeOffset nextRunTime = DateTimeOffset.UtcNow.AddMinutes(DELAY_MINUTES);

            Edata pending = FindPendingTask(runningContext, specification, taskType);
            if (pending != null)
            {
                PlainDictionary payload = LoadPayload(runningContext, pending, specification);
                MergePayload(payload, roles, full, source, changes);

                pending[specification.StatusBfield.EntityFieldName] = (int)SysTaskStatus.Scheduled;
                pending[specification.NextRunTimeBfield.EntityFieldName] = nextRunTime;
                pending[specification.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
                pending[specification.RetryCountBfield.EntityFieldName] = 0;
                pending[specification.PayloadBfield.EntityFieldName] = XmlUtil.Serialize(runningContext.Kernel, payload);
                pending[specification.CommentBfield.EntityFieldName] = COMMENT;
                EdataModifyCommand.Execute(runningContext, pending);

                Logger.Info($"角色继承重算调度 source={source} affectedRoles={roles.Count} full={full} nextRunTime={nextRunTime:O} mode=reschedule");
                return true;
            }

            PlainDictionary newPayload = new PlainDictionary();
            MergePayload(newPayload, roles, full, source, changes);

            ISysTaskHandler handler = SysTaskHandlerManager.GetInstance(runningContext.Kernel).Get(taskType);
            SysTaskInstance task = SysTaskInstance.CreateForHandler(runningContext, handler, newPayload);
            task.Status = SysTaskStatus.Scheduled;
            task.NextRunTime = nextRunTime;
            task.Comment = COMMENT;
            task.MaxRetryCount = DEFAULT_MAX_RETRY_COUNT;

            Principal principal = Principal.Current;
            if (principal != null && principal.Identity != null && !principal.Identity.UserKey.IsEmpty)
            {
                task.UserKey = principal.Identity.UserKey;
            }
            else
            {
                Logger.Warn($"角色继承重算调度失败 source={source} reason=UserKeyEmpty");
                return false;
            }

            taskService.Create(runningContext, task);

            Logger.Info($"角色继承重算调度 source={source} affectedRoles={roles.Count} full={full} nextRunTime={nextRunTime:O} mode=create task={task.Id}");
            return true;
        }

        /// <summary>
        /// 查找未完成的同一类延迟任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="specification"></param>
        /// <param name="taskType"></param>
        /// <returns></returns>
        private static Edata FindPendingTask(IRunningContext runningContext, SysTaskBentitySpec specification, Comb taskType)
        {
            return runningContext.Actuator<IDao>().CreateCriteria(specification.EntityName)
                .Add(VariableExpression.Eq(specification.TypeBfield.EntityFieldName, taskType))
                .Add(VariableExpression.In(
                    specification.StatusBfield.EntityFieldName,
                    (int)SysTaskStatus.Created,
                    (int)SysTaskStatus.Scheduled,
                    (int)SysTaskStatus.FailedRetrying))
                .Add(VariableExpression.Eq(specification.CommentBfield.EntityFieldName, COMMENT))
                .AddOrder(Order.Desc(specification.CreatedTimeBfield.EntityField.ToExpression()))
                .SetMaxResults(1)
                .UniqueResult();
        }

        /// <summary>
        /// 读取已有任务的载荷
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="specification"></param>
        /// <returns></returns>
        private static PlainDictionary LoadPayload(IRunningContext runningContext, Edata data, SysTaskBentitySpec specification)
        {
            string text = data.GetString(specification.PayloadBfield.EntityFieldName);
            if (string.IsNullOrEmpty(text))
            {
                return new PlainDictionary();
            }

            return XmlUtil.Deserialize<PlainDictionary>(runningContext.Kernel, text) ?? new PlainDictionary();
        }

        /// <summary>
        /// 合并受影响角色、全量标记、触发次数和来源
        /// </summary>
        /// <param name="payload"></param>
        /// <param name="roles"></param>
        /// <param name="full"></param>
        /// <param name="source"></param>
        internal static void MergePayload(PlainDictionary payload, IEnumerable<DataKey> roles, bool full, string source, IEnumerable<RoleInheritEdgeChange> changes = null)
        {
            HashSet<DataKey> mergedRoles = new HashSet<DataKey>();
            string existingRoles = payload.Contains(RoleInheritRecalculateSysTaskHandler.PAYLOAD_AFFECTED_ROLES)
                ? payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_AFFECTED_ROLES] as string
                : null;
            if (!string.IsNullOrEmpty(existingRoles))
            {
                foreach (string part in existingRoles.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    DataKey role = Plain.DeserializeDataKey(part);
                    if (!role.IsEmpty)
                    {
                        mergedRoles.Add(role);
                    }
                }
            }

            foreach (DataKey role in roles ?? Enumerable.Empty<DataKey>())
            {
                if (!role.IsEmpty)
                {
                    mergedRoles.Add(role);
                }
            }

            bool existingFull = payload.Contains(RoleInheritRecalculateSysTaskHandler.PAYLOAD_FULL)
                && payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_FULL] is bool boolean
                && boolean;
            int existingTriggerCount = payload.Contains(RoleInheritRecalculateSysTaskHandler.PAYLOAD_TRIGGER_COUNT)
                && payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_TRIGGER_COUNT] is int count
                    ? count
                    : 0;

            payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_AFFECTED_ROLES] =
                string.Join(";", mergedRoles.Select(item => Plain.Serialize(item)));
            payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_FULL] = existingFull || full;
            payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_TRIGGER_COUNT] = existingTriggerCount + 1;
            payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_SOURCE] = source ?? string.Empty;

            Dictionary<string, RoleInheritEdgeChange> mergedChanges = new Dictionary<string, RoleInheritEdgeChange>();
            string existingChanges = payload.Contains(RoleInheritRecalculateSysTaskHandler.PAYLOAD_CHANGED_EDGES)
                ? payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_CHANGED_EDGES] as string
                : null;
            if (!string.IsNullOrEmpty(existingChanges))
            {
                foreach (string part in existingChanges.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (RoleInheritEdgeChange.TryParse(part, out RoleInheritEdgeChange parsed))
                    {
                        mergedChanges[ChangeKey(parsed)] = parsed;
                    }
                }
            }

            foreach (RoleInheritEdgeChange change in changes ?? Enumerable.Empty<RoleInheritEdgeChange>())
            {
                if (change != null && !change.From.IsEmpty && !change.To.IsEmpty)
                {
                    mergedChanges[ChangeKey(change)] = change;
                }
            }

            payload[RoleInheritRecalculateSysTaskHandler.PAYLOAD_CHANGED_EDGES] =
                string.Join(";", mergedChanges.Values.Select(item => item.Serialize()));
        }

        private static string ChangeKey(RoleInheritEdgeChange change)
        {
            return Plain.Serialize(change.From) + "|" + Plain.Serialize(change.To);
        }
    }
}

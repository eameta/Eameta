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
using Ea.Data;
using Ea.Expressive;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承状态快照
    /// </summary>
    public sealed class RoleInheritStateSnapshot
    {
        public DataKey DataKey { get; set; }
        public long Version { get; set; }
        public string LockOwner { get; set; }
        public DateTimeOffset LockTime { get; set; }
        public DateTimeOffset UpdatedTime { get; set; }
    }

    /// <summary>
    /// 角色继承状态存储：版本读取、锁定、释放并递增版本
    /// </summary>
    public static class RoleInheritStateStore
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, out RoleInheritStateSnapshot state)
        {
            state = null;
            if (!BentitySpec.TryGetValid<RoleInheritStateBentitySpec>(runningContext, out RoleInheritStateBentitySpec specification))
            {
                return false;
            }

            Edata data = runningContext.Actuator<IDao>().CreateCriteria(specification.EntityName)
                .Add(VariableExpression.Eq(specification.KeyBfield.EntityFieldName, RoleInheritStateInitialization.STATE_KEY))
                .UniqueResult();
            if (data == null)
            {
                RoleInheritStateInitialization.Ensure(runningContext);
                data = runningContext.Actuator<IDao>().CreateCriteria(specification.EntityName)
                    .Add(VariableExpression.Eq(specification.KeyBfield.EntityFieldName, RoleInheritStateInitialization.STATE_KEY))
                    .UniqueResult();
                if (data == null)
                {
                    return false;
                }
            }

            state = new RoleInheritStateSnapshot
            {
                DataKey = data.DataKey,
                Version = data.GetInt64(specification.VersionBfield.EntityFieldName),
                LockOwner = data.GetString(specification.LockOwnerBfield.EntityFieldName) ?? string.Empty,
                LockTime = data.GetDateTimeOffset(specification.LockTimeBfield.EntityFieldName),
                UpdatedTime = data.GetDateTimeOffset(specification.UpdatedTimeBfield.EntityFieldName)
            };
            return true;
        }

        /// <summary>
        /// 尝试获取闭包更新锁
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="owner"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public static bool TryAcquire(IRunningContext runningContext, string owner, TimeSpan timeout)
        {
            if (!TryGet(runningContext, out RoleInheritStateSnapshot state))
            {
                return false;
            }

            DateTimeOffset now = DateTimeOffset.UtcNow;
            if (!string.IsNullOrEmpty(state.LockOwner) && state.LockTime + timeout > now)
            {
                return false;
            }

            BentitySpec.TryGetValid<RoleInheritStateBentitySpec>(runningContext, out RoleInheritStateBentitySpec specification);
            NameObjectCollection values = new NameObjectCollection();
            values[specification.LockOwnerBfield.EntityFieldName] = owner ?? string.Empty;
            values[specification.LockTimeBfield.EntityFieldName] = now;

            Expression condition = Expression.And(
                VariableExpression.Eq(specification.KeyBfield.EntityFieldName, RoleInheritStateInitialization.STATE_KEY),
                Expression.Or(
                    VariableExpression.Eq(specification.LockOwnerBfield.EntityFieldName, string.Empty),
                    VariableExpression.Lt(specification.LockTimeBfield.EntityFieldName, now - timeout)));

            return runningContext.Actuator<IDao>().Update(state.DataKey, values, condition) > 0;
        }

        /// <summary>
        /// 释放锁并递增版本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="owner"></param>
        /// <returns></returns>
        public static bool ReleaseAndIncrement(IRunningContext runningContext, string owner)
        {
            if (!TryGet(runningContext, out RoleInheritStateSnapshot state)
                || (state.LockOwner ?? string.Empty) != (owner ?? string.Empty))
            {
                return false;
            }

            BentitySpec.TryGetValid<RoleInheritStateBentitySpec>(runningContext, out RoleInheritStateBentitySpec specification);
            NameObjectCollection values = new NameObjectCollection();
            values[specification.LockOwnerBfield.EntityFieldName] = string.Empty;
            values[specification.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
            values[specification.VersionBfield.EntityFieldName] = state.Version + 1;
            values[specification.UpdatedTimeBfield.EntityFieldName] = DateTimeOffset.UtcNow;
            return runningContext.Actuator<IDao>().Update(state.DataKey, values, null) > 0;
        }
    }
}

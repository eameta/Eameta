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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Triggering;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承项对应的表数据修改，重算相关的角色继承数据
    /// </summary>
    sealed class RoleInheritItemModifyingTrigger : AbstractRoleInheritItemTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleInheritBentitySpec"></param>
        /// <param name="roleInheritItem"></param>
        internal RoleInheritItemModifyingTrigger(RoleInheritBentitySpec roleInheritBentitySpec, RoleInheritItem roleInheritItem)
            : base(Plain.DeserializeComb("037a27f68c400d46a3e0d6f3457e7e41"), roleInheritBentitySpec, roleInheritItem, DataStatus.Existing, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            List<DataKey> changedRoles = new List<DataKey>();
            List<RoleInheritEdgeChange> changes = new List<RoleInheritEdgeChange>();
            CollectRoleKeys(runningContext, data?.GetOriginal(), changedRoles);
            CollectRoleKeys(runningContext, data, changedRoles);
            CollectChanges(runningContext, data?.GetOriginal(), false, changes);
            CollectChanges(runningContext, data, true, changes);
            if (changedRoles.Count == 0)
            {
                return;
            }

            RoleInheritImpact impact = RoleInheritTriggerHelper.Analyze(runningContext, changedRoles);
            RoleInheritTriggerHelper.ScheduleOrApply(runningContext, impact, "角色继承项修改", changes);
        }

        /// <summary>
        /// 收集修改前后的直接边变更
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="isAdd"></param>
        /// <param name="target"></param>
        private void CollectChanges(IRunningContext runningContext, Edata data, bool isAdd, List<RoleInheritEdgeChange> target)
        {
            if (data == null)
            {
                return;
            }

            DataKey fromKey = RoleInheritItem.FromJoinSequence.GetDataKey(runningContext, data);
            DataKey toKey = RoleInheritItem.ToJoinSequence.GetDataKey(runningContext, data);
            if (!fromKey.IsEmpty && !toKey.IsEmpty)
            {
                target.Add(new RoleInheritEdgeChange { From = fromKey, To = toKey, IsAdd = isAdd });
            }
        }

        /// <summary>
        /// 从修改前或修改后的数据里取出 from/to 角色
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="target"></param>
        private void CollectRoleKeys(IRunningContext runningContext, Edata data, List<DataKey> target)
        {
            if (data == null)
            {
                return;
            }

            DataKey fromKey = RoleInheritItem.FromJoinSequence.GetDataKey(runningContext, data);
            DataKey toKey = RoleInheritItem.ToJoinSequence.GetDataKey(runningContext, data);
            if (!fromKey.IsEmpty)
            {
                target.Add(fromKey);
            }
            if (!toKey.IsEmpty)
            {
                target.Add(toKey);
            }
        }
    }
}

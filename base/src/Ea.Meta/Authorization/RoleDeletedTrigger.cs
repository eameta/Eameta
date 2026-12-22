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
using Ea.Data.Triggering;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色删除后：登记角色继承重算，处理被删角色作为中间节点导致的闭包变化
    /// </summary>
    sealed class RoleDeletedTrigger : AbstractDataTrigger
    {
        private static readonly ILogger Logger = Log.GetLogger(typeof(RoleDeletedTrigger));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        internal RoleDeletedTrigger(Entity entity)
            : base(entity.Id.Xor(Plain.DeserializeComb("037a2802a1b2c3d4e5f60718293a4b5d")), entity.Name, DataStatus.Deleting, null, DataTriggerStage.After)
        {
            SourceMetaModel = entity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            DataKey roleKey = data.DataKey;
            if (roleKey.IsEmpty)
            {
                return;
            }

            RoleInheritTriggerHelper.ScheduleOrApply(
                runningContext,
                new RoleInheritImpact(new[] { roleKey }, false),
                "角色删除");
            Logger.Info($"角色删除重算登记 role={roleKey}");
        }
    }
}

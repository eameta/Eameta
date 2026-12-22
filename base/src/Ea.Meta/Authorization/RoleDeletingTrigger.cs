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
using Ea.Data.Triggering;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色删除前：按被删角色反查用户角色，做最小缓存/关系失效
    /// </summary>
    sealed class RoleDeletingTrigger : AbstractDataTrigger
    {
        private static readonly ILogger Logger = Log.GetLogger(typeof(RoleDeletingTrigger));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        internal RoleDeletingTrigger(Entity entity)
            : base(entity.Id.Xor(Plain.DeserializeComb("037a2801a1b2c3d4e5f60718293a4b5c")), entity.Name, DataStatus.Deleting, null, DataTriggerStage.Before)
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

            UserRoleCalculator calculator = new UserRoleCalculator();
            int affectedUsers = 0;
            try
            {
                affectedUsers = calculator.CountUsersByRoles(runningContext, new[] { roleKey });
            }
            catch (Exception ex)
            {
                Logger.Warn($"统计角色删除影响用户失败 role={roleKey}：{ex.Message}");
            }

            calculator.ReleaseByRoles(runningContext, new[] { roleKey });
            Logger.Info($"角色删除失效 role={roleKey} affectedUsers={affectedUsers}");
        }
    }
}

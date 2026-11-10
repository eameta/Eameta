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
using System.Text;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class RoleRightDeleteCommand: AbstractCommand
    {
        private readonly DataKey roleKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleKey"></param>
        public RoleRightDeleteCommand(DataKey roleKey)
        {
            ArgumentValidation.CheckEmpty("roleKey", roleKey);
            this.roleKey = roleKey;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            RoleRightBentitySpec specification = Service<IBentitySpecService>().GetValid<RoleRightBentitySpec>();
            RunningContext.Actuator<IDao>().CreateCriteria(specification.EntityName)
                .Add(specification.RoleBfield.EntityBicite.BuildEq(roleKey))
                .Delete();
            Service<IRightService>().RefreshRoleRight(roleKey);

            try
            {
                Ea.Logging.AuditEntry entry = Ea.Logging.AuditEntry.ForData(
                    new DataKey(specification.Bentity.Entity.Sn, Comb.Empty), Ea.Logging.AuditAction.PermissionChange, null, 1,
                    $"RoleKey={roleKey}");
                entry.Category = Ea.Logging.AuditCategory.Permission;
                entry.Client = Ea.Logging.AuditClient.Web;
                Log.GetLogger(typeof(RoleRightDeleteCommand)).Audit(entry);
            }
            catch
            {
                // 审核日志写入失败不影响权限删除
            }
        }
    }
}

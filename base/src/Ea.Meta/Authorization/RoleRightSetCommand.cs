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
    public sealed class RoleRightSetCommand: AbstractCommand
    {
        private readonly RoleRight roleRight;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleRight"></param>
        public RoleRightSetCommand(RoleRight roleRight)
        {
            ArgumentValidation.CheckNull(nameof(roleRight), roleRight);
            this.roleRight = roleRight;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            RoleRightBentitySpec specification = Service<IBentitySpecService>().GetValid<RoleRightBentitySpec>();

            Edata data = RunningContext.Actuator<IDao>().CreateCriteria(specification.EntityName, true)
                .Add(specification.RoleBfield.EntityBicite.BuildEq(roleRight.RoleKey))
                .UniqueResult();
            if (data == null)
            {
                data = new Edata(specification.Bentity.Entity);
                data.SetId(Comb.NewComb());
                data.SetDataKey(specification.RoleBfield.EntityBicite, roleRight.RoleKey);
            }

            data[specification.ContentBfield.EntityFieldName] = XmlUtil.Serialize(Kernel, roleRight);
            RunningContext.Actuator<IDao>().Save(data);
            Service<IRightService>().RefreshRoleRight(roleRight.RoleKey);

            try
            {
                Ea.Logging.AuditEntry entry = Ea.Logging.AuditEntry.ForData(
                    new DataKey(specification.Bentity.Entity.Sn, data.Id), Ea.Logging.AuditAction.PermissionChange, data.Status, 1,
                    $"RoleKey={roleRight.RoleKey}");
                entry.Category = Ea.Logging.AuditCategory.Permission;
                entry.Client = Ea.Logging.AuditClient.Web;
                Log.GetLogger(typeof(RoleRightSetCommand)).Audit(entry);
            }
            catch
            {
                // 审核日志写入失败不影响权限设置
            }
        }
    }
}

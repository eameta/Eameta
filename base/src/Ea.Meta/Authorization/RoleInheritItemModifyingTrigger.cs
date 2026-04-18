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
            new RoleInheritCalculator().Calculate(runningContext);
            new UserRoleCalculator().ReleaseAll(runningContext);
        }
    }
}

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
    /// 用户角色关系来源表修改时，释放用户对应的角色用户关系
    /// </summary>
    sealed class UserRoleUserModifyTrigger : AbstractUserRoleUserAlterTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="userRoleTransference"></param>
        internal UserRoleUserModifyTrigger(UserRoleBentitySpec userRoleBentitySpec, UserRoleTransference userRoleTransference)
            : base(Plain.DeserializeComb("0391a71e980539449402eb00619aa9fa"), userRoleBentitySpec, userRoleTransference, DataStatus.Existing, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            Release(runningContext, data.GetOriginal());
            Release(runningContext, data);
        }
    }
}

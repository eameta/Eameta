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
    /// 用户角色关系来源表新增时，释放用户对应的角色用户关系
    /// </summary>
    sealed class UserRoleUserAddTrigger : AbstractUserRoleUserAlterTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="userRoleTransference"></param>
        internal UserRoleUserAddTrigger(UserRoleBentitySpec userRoleBentitySpec, UserRoleTransference userRoleTransference)
            : base(Plain.DeserializeComb("0391a71b3d06fc428bcf4ceb85cdd586"), userRoleBentitySpec, userRoleTransference, DataStatus.New, DataTriggerStage.After)
        {
        }
    }
}

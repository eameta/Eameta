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
using Ea.Meta;
using Ea.Organization;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ISystemRoleService), typeof(IBentitySpecService), typeof(IBentityService))]
    sealed class SystemRoleService: AbstractService, ISystemRoleService
    {
        private IList<string> memberEntityNames;
        private SystemRoleAccessObject systemRoles;

        /// <summary>
        /// 
        /// </summary>
        public IList<string> MemberEntityNames
        {
            get { return memberEntityNames; }
        }

        /// <summary>
        /// 
        /// </summary>
        public SystemRoleAccessObject SystemRoles
        {
            get { return systemRoles; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            SystemRoleBentitySpec systemRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<SystemRoleBentitySpec>();

            if (!systemRoleSpec.IsValid())
            {
                return String.Format("{0} is invalid.", systemRoleSpec.GetType());
            }

            memberEntityNames = runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME).AsReadOnly();
            systemRoles = new SystemRoleAccessObject(systemRoleSpec, runningContext.Actuator<IDao>().CreateCriteria(systemRoleSpec.EntityName).List());
            return null;
        }
    }
}

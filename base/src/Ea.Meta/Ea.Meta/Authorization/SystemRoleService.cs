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

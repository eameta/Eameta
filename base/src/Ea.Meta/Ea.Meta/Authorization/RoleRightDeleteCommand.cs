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
        }
    }
}

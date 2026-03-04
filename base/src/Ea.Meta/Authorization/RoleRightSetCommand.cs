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
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Authorization;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class SystemRoleAddAttribute: Attribute
    {
        private readonly SystemRoles roles;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roles"></param>
        public SystemRoleAddAttribute(SystemRoles roles)
        {
            if ((roles & SystemRoles.Administrators) > 0)
            {
                roles |= SystemRoles.SuperAdministrators;
            }
            this.roles = roles;
        }

        /// <summary>
        /// 
        /// </summary>
        public SystemRoles Roles
        {
            get { return roles; }
        }
    }
}

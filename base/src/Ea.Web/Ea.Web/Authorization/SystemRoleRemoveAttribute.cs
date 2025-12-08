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
    public sealed class SystemRoleRemoveAttribute: Attribute
    {
        private readonly SystemRoles roles;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roles"></param>
        public SystemRoleRemoveAttribute(SystemRoles roles)
        {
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

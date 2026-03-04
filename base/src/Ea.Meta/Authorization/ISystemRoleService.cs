using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISystemRoleService: IService
    {
        /// <summary>
        /// 
        /// </summary>
        IList<string> MemberEntityNames { get; }

        /// <summary>
        /// 系统角色查询器
        /// </summary>
        SystemRoleAccessObject SystemRoles { get; }
    }
}

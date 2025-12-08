using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 系统角色
    /// </summary>
    [Flags]
    public enum SystemRoles
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 所有人
        /// </summary>
        Everyone = 0x1,
        /// <summary>
        /// 访客组
        /// </summary>
        Guests = 0x2,
        /// <summary>
        /// 管理员组
        /// </summary>
        Administrators = 0x4,
        /// <summary>
        /// 超级管理员组
        /// </summary>
        SuperAdministrators = 0x8,
        /// <summary>
        /// 设计者组
        /// </summary>
        Designers = 0x10,
        /// <summary>
        /// 诊断者组
        /// </summary>
        Diagnosticians = 0x20,
        /// <summary>
        /// 全部
        /// </summary>
        All = Everyone | Guests | Administrators | SuperAdministrators | Designers | Diagnosticians
    }
}

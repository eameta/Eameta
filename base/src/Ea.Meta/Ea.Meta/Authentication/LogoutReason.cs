using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 登出理由
    /// </summary>
    public enum LogoutReason
    {
        /// <summary>
        /// 登出
        /// </summary>
        Logout,
        /// <summary>
        /// 强制登出（服务器端注销会话）
        /// </summary>
        LogoutForce,
        /// <summary>
        /// 会话冲突（新会话登入）
        /// </summary>
        SessionConflict,
        /// <summary>
        /// 会话过期（超时无活动）
        /// </summary>
        SessionTimeout
    }
}

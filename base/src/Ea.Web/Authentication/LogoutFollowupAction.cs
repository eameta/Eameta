using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 注销后动作
    /// </summary>
    public enum LogoutFollowupAction
    {
        /// <summary>
        /// 本页重载
        /// </summary>
        Reload,
        /// <summary>
        /// 关闭窗口
        /// </summary>
        Close,
        /// <summary>
        /// 跳转
        /// </summary>
        Jump
    }
}

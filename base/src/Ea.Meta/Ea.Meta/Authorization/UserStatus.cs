using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 登录状态
    /// </summary>
    [EnumBfield]
    public enum UserStatus
    {
        /// <summary>
        /// 离线
        /// </summary>
        Offline = 0,
        /// <summary>
        /// 在线
        /// </summary>
        Online = 10
    }
}

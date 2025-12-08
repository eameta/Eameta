using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    public enum SsoInfoMatchMethod
    {
        /// <summary>
        /// 根据登录名匹配
        /// </summary>
        LoginName,

        /// <summary>
        /// 根据SSO标识匹配
        /// </summary>
        SsoId
    }
}

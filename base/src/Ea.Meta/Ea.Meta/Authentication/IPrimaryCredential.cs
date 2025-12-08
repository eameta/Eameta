using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPrimaryCredential : ICredential
    {
        /// <summary>
        /// 认证身份，返回登录账号标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        AuthenticatingResult Authenticate(IRunningContext runningContext);
    }
}

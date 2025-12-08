using System;
using System.Collections.Generic;
using System.Text;
using Ea.Json;

namespace Ea.Authentication
{
    /// <summary>
    /// 身份证明接口
    /// </summary>
    public interface ICredential
    {
        /// <summary>
        /// 身份认证
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        AuthenticatingResult Authenticate(IRunningContext runningContext, Comb identityId);
    }
}

using System;
using Ea.Json;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCredential : ICredential
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        AuthenticatingResult ICredential.Authenticate(IRunningContext runningContext, Comb identityId)
        {
            return Authenticate(runningContext, identityId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        protected abstract AuthenticatingResult Authenticate(IRunningContext runningContext, Comb identityId);
    }
}
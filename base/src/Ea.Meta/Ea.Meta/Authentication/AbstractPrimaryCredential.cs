using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPrimaryCredential: AbstractCredential, IPrimaryCredential
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        AuthenticatingResult IPrimaryCredential.Authenticate(IRunningContext runningContext)
        {
            return Authenticate(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract AuthenticatingResult Authenticate(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        protected override AuthenticatingResult Authenticate(IRunningContext runningContext, Comb loginableId)
        {
            AuthenticatingResult result = Authenticate(runningContext);
            return result.LoginableId == loginableId ? AuthenticatingResult.CreateSuccess(loginableId, result.LoginName, DataKey.Empty) : AuthenticatingResult.CreateFailure("Identity id not equals!");
        }
    }
}

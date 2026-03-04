using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IdentityExpressionResourceAndContextProviderProvider : IExpressionResourceAndContextProviderProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsDynamic => true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IExpressionContextProvider CreateContext(IRunningContext runningContext)
        {
            return new IdentityExpressionContextProvider();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IExpressionResourceProvider CreateResource(IRunningContext runningContext)
        {
            return new IdentityExpressionResourceProvider().Initialize(runningContext);
        }
    }
}

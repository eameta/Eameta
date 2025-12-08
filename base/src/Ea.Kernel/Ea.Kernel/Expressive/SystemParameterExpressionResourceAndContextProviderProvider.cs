using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SystemParameterExpressionResourceAndContextProviderProvider : IExpressionResourceAndContextProviderProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsDynamic => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IExpressionContextProvider CreateContext(IRunningContext runningContext)
        {
            return new SystemParameterExpressionContextProvider();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IExpressionResourceProvider CreateResource(IRunningContext runningContext)
        {
            return new SystemParameterExpressionResourceProvider(runningContext.Kernel);
        }
    }
}

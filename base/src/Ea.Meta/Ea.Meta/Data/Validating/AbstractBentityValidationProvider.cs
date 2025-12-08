using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBentityValidationProvider : IBentityValidationProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<IBentityValidation> IBentityValidationProvider.GetAll(IRunningContext runningContext)
        {
            return GetAll(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract IEnumerable<IBentityValidation> GetAll(IRunningContext runningContext);
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IApplicationFrameworkService))]
    public class ApplicationFrameworkService : AbstractPrimaryMetaModelService, IApplicationFrameworkService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <return></return>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            return base.OnStartWithResult(runningContext);
        }
    }
}

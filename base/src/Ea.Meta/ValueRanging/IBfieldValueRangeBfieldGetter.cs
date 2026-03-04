using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldValueRangeBfieldGetter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<Bfield> Get(IRunningContext runningContext, string entityName);
    }
}

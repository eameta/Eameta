using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITypeValueRangeTypeGetter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        ICollection<Type> Get(IRunningContext runningContext);
    }
}

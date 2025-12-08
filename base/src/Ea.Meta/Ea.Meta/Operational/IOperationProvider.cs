using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOperationProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        ICollection<Operation> GetAll(IRunningContext runningContext);
    }
}

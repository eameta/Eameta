using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityConfiguratorHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentities"></param>
        /// <returns></returns>
        IEnumerable<Bentity> OnBeforeAdding(IRunningContext runningContext, ICollection<Bentity> bentities);
    }
}

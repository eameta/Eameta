using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFileUrlAccess
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        string GetUrl(IRunningContext runningContext, Comb fileIndexId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IByModule
    {
        /// <summary>
        /// 获取所属模块
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Comb GetModuleId(IRunningContext runningContext);
    }
}

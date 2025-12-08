using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 性能日志类型接口
    /// </summary>
    public interface IPerformance
    {
        /// <summary>
        /// 
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string GetDisplayName(Kernel kernel);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 轮询时调度任务执行器接口
    /// </summary>
    public interface IPollingJobExecutor
    {
        /// <summary>
        /// 
        /// </summary>
        void Execute();
    }
}

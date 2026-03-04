using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 轮询式调度任务
    /// </summary>
    [DisallowConcurrentExecution]
    sealed class PollingJob<T>: AbstractJob where T: IPollingJobExecutor, new()
    {
        readonly T executor;

        /// <summary>
        /// 
        /// </summary>
        public PollingJob()
        {
            executor = new T();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        protected override void Execute(IJobExecutionContext context)
        {
            executor.Execute();
        }
    }
}

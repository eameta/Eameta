using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 调度任务导入接口
    /// </summary>
    public interface IJobImporter
    {
        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        void Process(IRunningContext runningContext, IScheduler scheduler);
    }
}

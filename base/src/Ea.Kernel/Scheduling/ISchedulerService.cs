using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 任务调度器服务接口
    /// </summary>
    public interface ISchedulerService: IService
    {
        /// <summary>
        /// 暂停所有
        /// </summary>
        void PauseAll();

        /// <summary>
        /// 恢复所有运行
        /// </summary>
        void ResumeAll();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        List<JobSituation> GetJobs(string groupName);
    }
}

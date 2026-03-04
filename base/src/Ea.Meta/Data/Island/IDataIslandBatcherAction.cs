using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Island
{
    /// <summary>
    /// 数据岛批处理器动作，用于在执行过程中生成动作，比如：遇到子表变化时为主表生成聚合动作
    /// </summary>
    public interface IDataIslandBatcherAction
    {
        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="batcher"></param>
        void Execute(IRunningContext runningContext, DataIslandBatcher batcher);
    }
}

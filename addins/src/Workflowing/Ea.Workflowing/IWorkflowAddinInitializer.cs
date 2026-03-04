using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 流程插件初始化器接口，用于统一分布在多个插件中的流程初始化动作
    /// </summary>
    public interface IWorkflowAddinInitializer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void Initialize(IRunningContext runningContext);
    }
}

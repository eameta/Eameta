using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractAutomaticActivity: Activity
    {
        /// <summary>
        /// 激活节点实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void ActivateImpl(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            // 激活时直接调用执行
            Execute(runningContext, workflowRunner, instance, isInstantiating);
            instance.OnComplete();
        }
    }
}

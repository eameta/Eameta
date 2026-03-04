using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 前后加签人工节点基类
    /// </summary>
    public abstract class AbstractPrePostManualActivity : AbstractManualActivity
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualType GetManualType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.ManualType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkType GetWorkType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.WorkType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override ManualWorkOrder GetWorkOrder(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.WorkOrder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override bool GetRefuseFirst(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.RefuseFirst;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override decimal GetEndBoundRatio(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.EndBoundRatio;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected override int GetEndBound(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
        {
            return instance.RootActivity.EndBound;
        }
    }
}

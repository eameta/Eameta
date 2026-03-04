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
    internal sealed class WorkflowSpecMetaModelProvider : AbstractSingletonMetaModelProvider<WorkflowSpec, IWorkflowSpecService>
    {
        /// <summary>
        /// 
        /// </summary>
        public WorkflowSpecMetaModelProvider() : base(nameof(WorkflowSpec))
        {
        }
    }
}

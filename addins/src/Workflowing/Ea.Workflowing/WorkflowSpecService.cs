using Ea.Data;
using Ea.Meta;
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
    [Service(typeof(IWorkflowSpecService), typeof(IBentityService))]
    internal sealed class WorkflowSpecService: AbstractSingletonMetaModelService<WorkflowSpec>, IWorkflowSpecService
    {
    }
}

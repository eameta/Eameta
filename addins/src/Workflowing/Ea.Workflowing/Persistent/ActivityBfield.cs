using Ea.Data;
using Ea.Data.Primitive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(CombType))]
    [XmlSerializable]
    [GuidAttribute("c7b19603-d98f-4d26-86a7-b5a083a70850")] //0396b1c78fd9264d86a7b5a083a70850
    public sealed class ActivityBfield : AbstractCombBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            WorkflowActivityBentitySpec workflowActivityBentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);
            WorkflowWorkItemBentitySpec workflowParticipantBentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            Comb workflowId;
            if (Parent.EntityName == workflowActivityBentitySpec.EntityName)
            {
                workflowId = data.GetComb(workflowActivityBentitySpec.WorkflowIdBfield.EntityFieldName);
            }
            else
            {
                workflowId = data.GetComb(workflowParticipantBentitySpec.WorkflowIdBfield.EntityFieldName);
            }

            Workflow workflow = runningContext.Service<IWorkflowService>().Get(workflowId);
            return workflow.Activities.Get(data.GetComb(EntityFieldName)).DisplayName.Get(runningContext);
        }
    }
}

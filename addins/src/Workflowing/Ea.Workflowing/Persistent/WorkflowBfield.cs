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
    [GuidAttribute("c6b19603-720a-4361-a025-4795cf1284d9")] //0396b1c60a726143a0254795cf1284d9
    public sealed class WorkflowBfield : AbstractCombBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            Comb workflowId = (Comb)value;
            return runningContext.Service<IWorkflowService>().Get(workflowId).DisplayName.Get(runningContext);
        }
    }
}

using Ea.Data;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("92ce8903-eccb-4521-8f75-9d19954d0ca8")] //0389ce92cbec21458f759d19954d0ca8
    public sealed class WorkflowInstanceDetailResponderExtension: AbstractDetailResponderExtension, IEdataLocalizer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        void IEdataLocalizer.AddParametersTo(IRunningContext runningContext, DataKey dataKey, NameObjectCollection parameters)
        {
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, dataKey);
            parameters.Add(WebParms.WORKFLOW_INSTANCE, dataKey.Id);
            parameters.Add(WebParms.WORKFLOW, data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string EntityName
        {
            get => Bentity?.EntityName;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Comb OperationId
        {
            get => Operation == null ? Comb.Empty : Operation.Id;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Bentity GetBentity(IRunningContext runningContext)
        {
            return BentitySpec.Get<WorkflowBentitySpec>(runningContext).Bentity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Operation GetOperation(IRunningContext runningContext)
        {
            string entityName = BentitySpec.Get<WorkflowBentitySpec>(runningContext).EntityName;
            return BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, entityName);
        }
    }
}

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
    [OperationResponderExtension(typeof(AddOperation))]
    [GuidAttribute("29c28903-ca26-4214-99b8-3990b3c57d5c")] //0389c22926ca144299b83990b3c57d5c
    public sealed class CreateWorkflowInstanceResponderExtension : AbstractAddResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string EntityName
        {
            get => Bentity?.EntityName;
            set {}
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
            return BentityOperation.NullSafeGetDefault<AddOperation>(runningContext, entityName);
        }
    }
}

using System;
using System.Runtime.InteropServices;
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [GuidAttribute("92d77403-70df-4f4f-92a4-ffce8edbd383")] //0374d792df704f4f92a4ffce8edbd383
    public sealed class SplitActivity : AbstractAutomaticActivity
    {
        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.Split;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            instance.StartingAt = DateTimeUtil.Now();
            instance.OnComplete();
        }
    }
}
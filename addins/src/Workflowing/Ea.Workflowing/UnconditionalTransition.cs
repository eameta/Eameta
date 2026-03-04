using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 无条件转移
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("18d67403-b5e6-4b22-b229-dd0e3a108405")] //0374d618e6b5224bb229dd0e3a108405
    public sealed class UnconditionalTransition : Transition
    {
        /// <summary>
        /// 
        /// </summary>
        public UnconditionalTransition()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toActivityId"></param>
        public UnconditionalTransition(Comb toActivityId)
        {
            Id = Comb.NewComb();
            ToActivityId = toActivityId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return runningContext.GetString(GetType());
        }
    }
}

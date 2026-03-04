using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 缺省连接弧（仅当其它连接弧无效时才生效）
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("92d77403-aeba-4f80-acd7-d1ce3beb915c")] //0374d792baae804facd7d1ce3beb915c
    public sealed class OtherwiseTransition: Transition
    {
        /// <summary>
        /// 
        /// </summary>
        public OtherwiseTransition()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toActivityId"></param>
        public OtherwiseTransition(Comb toActivityId)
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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Participants
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("89667c03-6c1f-4fbd-bd93-84330fe581a7")] //037c66891f6cbd4fbd9384330fe581a7
    public sealed class ReferenceActivityParticipant: ManualActivityParticipant
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb ReferenceActivityId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ManualActivity ReferenceActivity
        {
            get;
            private set;
        }
    }
}

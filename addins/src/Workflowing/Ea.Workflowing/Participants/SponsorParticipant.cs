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
    /// 流程发起人
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("87667c03-80f5-4393-848a-9a26abe3a2ef")] //037c6687f5809343848a9a26abe3a2ef
    public sealed class SponsorParticipant: ManualActivityParticipant
    {
    }
}

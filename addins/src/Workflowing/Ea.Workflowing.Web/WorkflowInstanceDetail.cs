using Ea.Web.Responsive;
using Ea.Web;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Data;
using Ea.Web.Mold;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(WorkflowInstanceDetailResponderExtension))]
    [XmlSerializable]
    [GuidAttribute("33d18903-0661-4851-a521-a714161d8106")] //0389d13361065148a521a714161d8106
    public sealed class WorkflowInstanceDetail : AbstractWorkflowInstancePage<WorkflowInstanceDetailResponderExtension>
    {
    }
}

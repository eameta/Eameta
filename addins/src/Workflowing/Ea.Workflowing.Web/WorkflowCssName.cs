using Ea.Web;
using Ea.Web.Css;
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
    [EnumCssGroup]
    [GuidAttribute("ee2d9d03-5e98-4c89-be6d-64ca744287e6")] //039d2dee985e894cbe6d64ca744287e6
    public enum WorkflowCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(WorkflowGraph))]
        [EnumCssName(EnumCssType.Meta, "039d2df0087f6d49941f77cb31ab1a74", FixedName = "ea-workflow-graph")]
        Graph
    }
}

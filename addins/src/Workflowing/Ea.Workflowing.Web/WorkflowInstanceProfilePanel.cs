using Ea.Authorization;
using Ea.Data;
using Ea.Web;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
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
    /// 流程基本信息面板
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [Children]
    [GuidAttribute("be159103-850c-4b4b-bc2a-4b03db52e483")] //039115be0c854b4bbc2a4b03db52e483
    public sealed class WorkflowInstanceProfilePanel: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public WorkflowInstanceProfilePanel() : base(HtmlTag.Div, DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            BentityRuntimeAccess bentityRuntimeAccess = new BentityRuntimeAccess(new JoinBentityRoot(), null);

            current.Set(bentityRuntimeAccess);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<BentityRuntimeAccess>();
        }
    }
}

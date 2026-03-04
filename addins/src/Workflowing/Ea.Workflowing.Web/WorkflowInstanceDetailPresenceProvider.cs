using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Design;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class WorkflowInstanceDetailPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is WorkflowInstanceDetail ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();

            Kernel kernel = runningContext.Kernel;

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<NormalHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Head)
                .AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Body)
                .AppendTo<HtmlDiv>(root.Controls);

            // 流程基本信息
            ControlAnatomy.Create<WorkflowInstanceProfilePanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<WorkflowInstanceProfilePanelDynamicPresence>())
                .AppendTo(body.Controls);

            // 流程实例数据面板
            ControlAnatomy.Create<WorkflowInstanceDataPanel>(runningContext)
                .AppendTo(body.Controls);

            // 参与人列表面板
            ControlAnatomy.Create<ActivityInstancesPanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ActivityInstancesPanelDynamicPresence>())
                .AppendTo(body.Controls);

        }
    }
}

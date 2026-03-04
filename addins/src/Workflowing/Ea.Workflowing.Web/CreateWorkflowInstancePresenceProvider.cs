using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Design;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CreateWorkflowInstancePresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is CreateWorkflowInstance ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
                .AddCss(MdiHeadCssName.Default)
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo(root.Controls).As<HtmlDiv>();

            // 流程基本信息
            HtmlFieldset baseInfo = new HtmlFieldset();
            body.Controls.Add(baseInfo);
            baseInfo.AddTitle(new HtmlText() { Value = new EnumText(UsualText.Profile)});
            baseInfo.AddCss(FieldsetCssName.Normal);
            new Sheet()
                .SetDynamicPresence(kernel.GetTypeId<CreateWorkflowInstanceSheetDynamicPresence>())
                .AppendTo(baseInfo.Body);

            // 按钮区
            ControlAnatomy.Create<ButtonsBar>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ButtonsBarEdataDynamicPresence>())
                .AppendTo(body.Controls);
        }
    }
}

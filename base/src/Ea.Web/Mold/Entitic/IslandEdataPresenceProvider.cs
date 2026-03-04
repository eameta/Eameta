using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Design;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IslandEdataPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is IslandEdata ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            Kernel kernel = runningContext.Kernel;
            root.Controls.Clear();

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<NormalHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo(root.Controls).As<HtmlDiv>();
            HtmlDiv bodySheet = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.BodySheet).AppendTo<HtmlDiv>(body.Controls);

            ControlAnatomy.Create<Sheet>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<EdataSheetViewDynamicPresence>())
                .AppendTo<Sheet>(bodySheet.Controls);
        }
    }
}

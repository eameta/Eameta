using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Design;
using Ea.Web.Mold.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BiciteBfieldSinglePickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is BiciteBfieldSinglePickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
                .SetDynamicPresence(kernel.GetTypeId<BiciteBfieldSinglePickerPopupMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo<HtmlDiv>(root.Controls);

            ControlAnatomy.Create<RequestedTabControl>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<BiciteBfieldSinglePickerPopupTabsDynamicPresence>())
                .AppendTo(body.Controls);
        }
    }
}

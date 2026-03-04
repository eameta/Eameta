using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Design;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MultipleSinglePickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is MultipleSinglePickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
                .SetDynamicPresence(kernel.GetTypeId<MultipleSinglePickerPopupMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            // 标签
            ControlAnatomy.Create<MultipleSinglePickerPopupTabsPanel>(runningContext).AppendTo(root.Controls);
        }
    }
}

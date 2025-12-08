using System;
using System.Collections.Generic;
using System.Text;
using Ea.Design;
using Ea.Web.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DetailPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is Detail ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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

            DetailResponderExtension responderExtension = root.Responder.GetExtension<DetailResponderExtension>(runningContext);

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<DetailHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo(root.Controls).As<HtmlDiv>();
            HtmlDiv bodySheet = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.BodySheet).AppendTo<HtmlDiv>(body.Controls);

            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(responderExtension.EntityName);
            SnippetPresenceKey detailSheetKey = bentityAppearance.EnsureDetailSheetKey(runningContext);
            Sheet sheet = ControlAnatomy.Create<Sheet>(runningContext)
                .SetReferencingPresence(detailSheetKey)
                .AppendTo<Sheet>(bodySheet.Controls);
            sheet.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = detailSheetKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });
            sheet.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = detailSheetKey.Id,
                MappedType = typeof(Edata),
                OwnerId = root.DesignId
            });
        }
    }
}

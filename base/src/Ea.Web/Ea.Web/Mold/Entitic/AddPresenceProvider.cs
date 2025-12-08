using Ea.Design;
using Ea.Web.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Markdig.Extensions.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class AddPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is Add ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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

            AddResponderExtension responderExtension = root.Responder.GetExtension<AddResponderExtension>(runningContext);

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<AddMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo(root.Controls).As<HtmlDiv>();
            HtmlDiv bodySheet = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.BodySheet).AppendTo<HtmlDiv>(body.Controls);

            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(responderExtension.EntityName);
            SnippetPresenceKey editSheetKey = bentityAppearance.EnsureEditSheetKey(runningContext);
            Sheet sheet = ControlAnatomy.Create<Sheet>(runningContext)
                .SetReferencingPresence(editSheetKey)
                .AppendTo<Sheet>(bodySheet.Controls);
            sheet.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = editSheetKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });
            sheet.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = editSheetKey.Id,
                MappedType = typeof(Edata),
                OwnerId = root.DesignId
            });

            ControlAnatomy.Create<ButtonsBar>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ButtonsBarEdataDynamicPresence>())
                .AppendTo(bodySheet.Controls);
        }
    }
}

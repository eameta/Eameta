using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Operational;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("44de7403-1903-4dbc-9ec3-aac826208757")] //0374de440319bc4d9ec3aac826208757
    sealed class ListMdiHeadDynamicPresence: AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead host)
        {
            host.AddCss(MdiHeadCssName.Default);
            ListResponderExtension extension = (ListResponderExtension)parent.Responder.GetExtension(runningContext);
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(extension.EntityName);
            if (!bentityAppearance.AddResponderKey.IsEmpty)
            {
                AddOperation addOperation = BentityOperation.NullSafeGetDefault<AddOperation>(runningContext, extension.EntityName);
                if (addOperation != null)
                {
                    new AddOperationHyperlink()
                        .AppendTo<AddOperationHyperlink>(host.Right)
                        .SetOperation(addOperation.Id)
                        .SetResponderKey(bentityAppearance.AddResponderKey)
                        .SetContent(new EnumText(UsualText.Add))
                        .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
                }
            }
        }
    }
}

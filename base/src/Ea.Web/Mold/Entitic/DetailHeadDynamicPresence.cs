using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Operational;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 详情页头
    /// </summary>
    [GuidAttribute("37de7403-0c92-4772-84e5-2dda9e2f6bdb")] //0374de37920c724784e52dda9e2f6bdb
    sealed class DetailHeadDynamicPresence: AbstractDynamicPresence<MdiHead>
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

            IBentityResponderExtension extension = (IBentityResponderExtension)parent.Responder.GetExtension(runningContext);
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(extension.EntityName);

            if (!bentityAppearance.ModifyResponderKey.IsEmpty)
            {
                // 修改链接
                new EdataHyperlink() { EntityName = extension.EntityName}
                    .SetResponderKey(bentityAppearance.ModifyResponderKey)
                    .SetContent(new EnumText(UsualText.Modify))
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                    .AppendTo(host.Right);
            }

            // 删除按钮
            DeleteOperation deleteOperation = BentityOperation.NullSafeGetDefault<DeleteOperation>(runningContext, extension.EntityName);
            if (deleteOperation != null)
            {
                DeleteOperationButton deleteButton = Control.Create<DeleteOperationButton>()
                    .SetOperationId(deleteOperation.Id)
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                    .AppendTo<DeleteOperationButton>(host.Right);
                deleteButton.Content = new EnumText(UsualText.Delete);
                deleteButton.ConfirmMessage = new EnumText(UsualText.DeleteConfirm);
            }
        }
    }
}

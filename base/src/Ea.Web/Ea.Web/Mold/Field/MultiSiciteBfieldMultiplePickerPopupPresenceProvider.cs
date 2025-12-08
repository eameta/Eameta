using Ea.Data;
using Ea.Design;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Entitic;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MultiSiciteBfieldMultiplePickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is MultiSiciteBfieldMultiplePickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
            MultiSiciteBfieldMultiplePickerPopupResponderExtension responderExtension = root.Responder.GetExtension<MultiSiciteBfieldMultiplePickerPopupResponderExtension>(runningContext);
            Bentity bentity = responderExtension.Bfield.SiciteBfield.TargetBentity;

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<MultiSiciteBfieldMultiplePickerPopupMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区域")
                .AppendTo<HtmlDiv>(root.Controls);

            // 便捷查询条件
            ControlAnatomy.Create<NormalQueryPanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<NormalQueryPanelDynamicPresence>())
                .AppendTo(queryPanel.Controls);

            // 表格区
            HtmlDiv tableArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Table)
                .SetDesignTitle("表格区")
                .AppendTo<HtmlDiv>(root.Controls);
            if (responderExtension.PageStyle == PageStyle.FluidHeight100R)
            {
                // 这里必须要有overflow-hidden，否则会自动撑开
                tableArea.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden);
            }

            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(bentity.EntityName);

            // 表格
            HtmlDiv responsiveContainer = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SizingCssName.H100)
                .SetIsShowClientId(true)
                .SetDesignTitle("响应式表格容器")
                .AppendTo<HtmlDiv>(tableArea.Controls);
            Table table = ControlAnatomy.Create<Table>(runningContext)
                .SetReferencingPresence(bentityAppearance.EnsurePopupTableKey(runningContext))
                .AppendTo<Table>(responsiveContainer.Controls);
            table.FrozenEnable = true;
            table.FrozenLeftColCount = 2;
            table.Responsive = false;

            HtmlDiv paginationArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Pagination)
                .SetDesignTitle("分页条区")
                .AppendTo<HtmlDiv>(root.Controls);

            HtmlDiv othersArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.PaginationOthers)
                .SetDesignTitle("分页条区其它内容")
                .AppendTo<HtmlDiv>(paginationArea.Controls);
            ControlAnatomy.Create<BatchChoiceView>(runningContext).AppendTo(othersArea.Controls);

            // 分页条
            ControlAnatomy.Create<Pagination>(runningContext)
                .AppendTo<Pagination>(paginationArea.Controls)
                .SetDynamicPresence(kernel.GetTypeId<PaginationFullDynamicPresence>());
        }
    }
}

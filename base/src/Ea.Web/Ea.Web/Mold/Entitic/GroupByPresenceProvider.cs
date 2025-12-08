using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Grouping;
using Ea.Design;
using Ea.Web.Expressive.Normal;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class GroupByPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            if (root.DataResource.MultiItems.ContainsSpec<GroupBy>())
            {
                return MatchLevel.Match;
            }
            return MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();

            GroupByResponderExtension responderExtension = root.Responder.GetExtension<GroupByResponderExtension>(runningContext);
            Kernel kernel = runningContext.Kernel;

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<GroupByHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区域")
                .AppendTo<HtmlDiv>(root.Controls);

            // 便捷查询条件
            ControlAnatomy.Create<NormalQueryPanel>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<NormalQueryPanelDynamicPresence>())
                .AppendTo(queryPanel.Controls);

            // 列表
            HtmlDiv responsiveContainer = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1)
                .SetIsShowClientId(true)
                .AppendTo<HtmlDiv>(root.Controls);
            if (responderExtension.PageStyle == Responsive.PageStyle.FluidHeight100R)
            {
                responsiveContainer.AddCss(FlexCssName.FlexGrow1);
            }

            // 表格
            ControlAnatomy.Create<Table>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<GroupByTableDynamicPresence>())
                .AppendTo<Table>(responsiveContainer.Controls);

            // 分页条
            ControlAnatomy.Create<Pagination>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<PaginationFullDynamicPresence>())
                .AppendTo<Pagination>(root.Controls);
        }
    }
}

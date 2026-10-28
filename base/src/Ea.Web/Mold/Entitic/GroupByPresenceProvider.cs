// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Grouping;
using Ea.Design;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive.Normal;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System.Collections.Generic;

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
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(responderExtension.EntityName);

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<GroupByHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区域")
                .AppendTo<HtmlDiv>(root.Controls);

            // 便捷查询条件
            SnippetPresenceKey normalQueryPanelKey = bentityAppearance.EnsureNormalQueryPanelKey(runningContext);
            NormalQueryPanel normalQueryPanel = ControlAnatomy.Create<NormalQueryPanel>(runningContext)
                .SetReferencingPresence(normalQueryPanelKey)
                .AppendTo<NormalQueryPanel>(queryPanel.Controls);
            normalQueryPanel.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = normalQueryPanelKey.Id,
                MappedType = typeof(QueryConditions),
                OwnerId = root.DesignId
            });
            normalQueryPanel.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = normalQueryPanelKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });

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

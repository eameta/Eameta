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
using Ea.Design;
using Ea.Web.Appearance;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SiciteMultiplePickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is SiciteMultiplePickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
            SiciteMultiplePickerPopupResponderExtension responderExtension = root.Responder.GetExtension<SiciteMultiplePickerPopupResponderExtension>(runningContext);
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(responderExtension.EntityName);

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<SiciteMultiplePickerPopupMdiHeadDynamicPresence>())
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

            // 表格区
            HtmlDiv tableArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Table)
                .SetDesignTitle("表格区")
                .AppendTo<HtmlDiv>(root.Controls);
            if (responderExtension.PageStyle == Responsive.PageStyle.FluidHeight100R)
            {
                // 这里必须要有overflow-hidden，否则会自动撑开
                tableArea.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden);
            }

            // 表格
            HtmlDiv responsiveContainer = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SizingCssName.H100)
                .SetIsShowClientId(true)
                .SetDesignTitle("响应式表格容器")
                .AppendTo<HtmlDiv>(tableArea.Controls);
            SnippetPresenceKey listTableKey = bentityAppearance.EnsurePopupTableKey(runningContext);
            Table table = ControlAnatomy.Create<Table>(runningContext)
                .SetReferencingPresence(listTableKey)
                .AppendTo<Table>(responsiveContainer.Controls);
            table.FrozenEnable = true;
            table.FrozenLeftColCount = 2;
            table.Responsive = false;
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(BatchChoice),
                OwnerId = root.DesignId
            });
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(QueryOrders),
                OwnerId = root.DesignId
            });
            table.DataResourceMapping.MultiItems.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(Edata),
                OwnerId = root.DesignId
            });

            // 分页导航区
            ApplicationAppearance aa = runningContext.Service<IApplicationAppearanceService>().Model;
            SnippetPresenceKey paginationNavKey = aa.EnsurePaginationNavPresenceKey(runningContext);
            HtmlDiv paginationArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Pagination)
                .SetDesignTitle("分页条区")
                .AppendTo<HtmlDiv>(root.Controls);

            HtmlDiv othersArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.PaginationOthers)
                .SetDesignTitle("分页条区其它内容")
                .AppendTo<HtmlDiv>(paginationArea.Controls);
            ControlAnatomy.Create<BatchChoiceView>(runningContext).AppendTo(othersArea.Controls);

            PaginationNav paginationNav = ControlAnatomy.Create<PaginationNav>(runningContext)
                .SetReferencingPresence(paginationNavKey)
                .AppendTo<PaginationNav>(paginationArea.Controls);
            paginationNav.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = paginationNavKey.Id,
                MappedType = typeof(BatchChoice),
                OwnerId = root.DesignId
            });
            paginationNav.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = paginationNavKey.Id,
                MappedType = typeof(WritablePagingInfo),
                OwnerId = root.DesignId
            });
        }
    }
}

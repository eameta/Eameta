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

using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Design;
using Ea.Web.Appearance;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive.Normal;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 数据批量查阅
    /// </summary>
    sealed class ListPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            if (root is List)
            {
                return MatchLevel.BestMatch;
            }

            if (root.DataResource.MultiItems.ContainsSpec<Bentity>())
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

            ListResponderExtension responderExtension = root.Responder.GetExtension<ListResponderExtension>(runningContext);
            bool isTree = responderExtension.Bentity.Entity.Tree != null;
            Kernel kernel = runningContext.Kernel;
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(responderExtension.EntityName);

            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ListMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).SetDesignTitle("页头区").AppendTo(root.Controls).Controls);

            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区")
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
                MappedType = typeof(QueryOrders),
                OwnerId = root.DesignId
            });
            normalQueryPanel.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = normalQueryPanelKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });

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
            SnippetPresenceKey listTableKey = bentityAppearance.EnsureListTableKey(runningContext);
            Table table = ControlAnatomy.Create<Table>(runningContext)
                .SetReferencingPresence(listTableKey)
                .AppendTo<Table>(responsiveContainer.Controls);
            table.Responsive = false;
            // 字段权限
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(BentityRuntimeAccess),
                OwnerId = root.DesignId
            });
            // 用于表格选取列
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(BatchChoice),
                OwnerId = root.DesignId
            });
            // 用于标题排序按钮
            table.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = listTableKey.Id,
                MappedType = typeof(QueryOrders),
                OwnerId = root.DesignId
            });
            // 主数据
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
            PaginationNav paginationNav = ControlAnatomy.Create<PaginationNav>(runningContext)
                .SetReferencingPresence(paginationNavKey)
                .AppendTo<PaginationNav>(root.Controls);
            // 呈现选取结果
            paginationNav.DataResourceMapping.Items.Add(new DataItemResourceMapping()
            {
                Id = Comb.NewComb(),
                MappedOwnerId = paginationNavKey.Id,
                MappedType = typeof(BatchChoice),
                OwnerId = root.DesignId
            });
            // 分页信息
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

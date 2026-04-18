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
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(bentity.EntityName);

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<MultiSiciteBfieldMultiplePickerPopupMdiHeadDynamicPresence>())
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
            if (responderExtension.PageStyle == PageStyle.FluidHeight100R)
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

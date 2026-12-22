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
    sealed class SiciteBfieldPickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is SiciteBfieldPickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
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
            SiciteBfieldPickerPopupResponderExtension responderExtension = root.Responder.GetExtension<SiciteBfieldPickerPopupResponderExtension>(runningContext);
            Bentity bentity = responderExtension.Bfield.TargetBentity;
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(bentity.EntityName);

            // 页头
            HtmlDiv headContainer = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo<HtmlDiv>(root.Controls);
            MdiHead head = ControlAnatomy.Create<MdiHead>(runningContext);
            head.SetDynamicPresence(kernel.GetTypeId<SiciteBfieldPickerPopupMdiHeadDynamicPresence>());
            head.AppendTo(headContainer.Controls);

            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Query).AppendTo<HtmlDiv>(root.Controls);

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
            // 外层已有 table-responsive 容器，表格自身不能再包一层
            Table table = ControlAnatomy.Create<Table>(runningContext)
                .AppendTo<Table>(responsiveContainer.Controls);
            table.SetDynamicPresence(kernel.GetTypeId<SiciteSinglePickerPopupTableDynamicPresence>());
            table.Responsive = false;

            // 分页条
            ControlAnatomy.Create<Pagination>(runningContext)
                .AppendTo<Pagination>(root.Controls)
                .SetDynamicPresence(kernel.GetTypeId<PaginationFullDynamicPresence>());
        }
    }
}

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

using System;
using System.Collections.Generic;
using Ea.Design;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Data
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

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<SiciteMultiplePickerPopupMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            // 查询区（固定控件，运行时按实际目标表的查询项生成，避免把替代表字段写进布局）
            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区域")
                .AppendTo<HtmlDiv>(root.Controls);
            ControlAnatomy.Create<SiciteMultiplePickerPopupNormalQueryPanel>(runningContext).AppendTo(queryPanel.Controls);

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

            // 表格（目标表无关，运行时按数据资源的目标表加载弹窗表格布局）
            HtmlDiv responsiveContainer = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SizingCssName.H100)
                .SetIsShowClientId(true)
                .SetDesignTitle("响应式表格容器")
                .AppendTo<HtmlDiv>(tableArea.Controls);
            ControlAnatomy.Create<SiciteSinglePickerPopupTablePanel>(runningContext).AppendTo(responsiveContainer.Controls);

            // 分页条区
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

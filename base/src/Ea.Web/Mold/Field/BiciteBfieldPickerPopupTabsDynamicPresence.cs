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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("cfd57403-c019-4332-875e-509a5471b6fb")] //0374d5cf19c03243875e509a5471b6fb
    sealed class BiciteBfieldPickerPopupTabsDynamicPresence : AbstractDynamicPresence<RequestedTabControl>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, RequestedTabControl root)
        {
            BiciteBfieldPickerPopupResponderExtension extension = (BiciteBfieldPickerPopupResponderExtension)parent.Responder.GetExtension(runningContext);

            foreach (EntityBiciteItem biciteItem in extension.Bfield.EntityBicite.Items)
            {
                QueryOperation queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, biciteItem.TargetEntityName);
                if (queryOperation == null || ( !designing && !queryOperation.Check(runningContext, true)))
                {
                    continue;
                }

                root.Create(queryOperation.Bentity.DisplayName.Get(runningContext), CreateTabContent(runningContext, designing, queryOperation, root));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="queryOperation"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private BiciteBfieldPickerPopupTabContent CreateTabContent(IRunningContext runningContext, bool designing, QueryOperation queryOperation, RequestedTabControl root)
        {
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(queryOperation.EntityName);

            BiciteBfieldPickerPopupTabContent tabContent = new BiciteBfieldPickerPopupTabContent(queryOperation);

            // 表格区
            HtmlDiv tableArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Table)
                .SetDesignTitle("表格区")
                .AppendTo<HtmlDiv>(tabContent.Controls);
            if (root.ResponderExtension.IsHeight100())
            {
                // 这里必须要有overflow-hidden，否则会自动撑开
                tableArea.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden);
            }

            // 响应式表格容器
            HtmlDiv responsiveContainer = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SizingCssName.H100)
                .SetIsShowClientId(true)
                .SetDesignTitle("响应式表格容器")
                .AppendTo<HtmlDiv>(tableArea.Controls);

            // 表格
            Table grid = new Table();
            grid.Responsive = false;
            responsiveContainer.Controls.Add(grid);
            bentityAppearance.DefaultTable.LoadSinglePicker(runningContext, designing, grid);

            // 分页条
            tabContent.Controls.Add(Pagination.CreateTableBottom(10));

            return tabContent;
        }
    }
}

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
using Ea.Data.Operational;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive.Normal;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("edf0f15b-85b8-406f-9bdf-1358003a1c21")] //5bf1f0edb8856f409bdf1358003a1c21
    public sealed class BiciteMultiplePickerPopupTabsPanel : Control, INamingContainer
    {
        RequestedTabControl tabControl;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            // 处理整高布局
            if (ResponderExtension.IsHeight100())
            {
                tabControl.AddCss(DisplayCssName.DFlex, FlexCssName.FlexColumn, SizingCssName.H100, OverflowCssName.OverflowHidden);
            }

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();

            Bentity[] bentities = DataContext.Get<MultipleSingleTargets>().Bentities;
            foreach (Bentity bentity in bentities)
            {
                QueryOperation queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, bentity.EntityName);
                if (queryOperation == null || !queryOperation.Check(RunningContext, true))
                {
                    continue;
                }

                TabPage tabPage = tabControl.Create(bentity.DisplayName.Get(RunningContext), CreateTabContent(RunningContext, false, queryOperation, tabControl));
                tabPage.Name = bentity.Entity.Sn.ToString();
            }
            tabControl.InitialActiveIndex = pickerOptions.InitialTargetEntitySn.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Controls.Add(tabControl = new RequestedTabControl());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="queryOperation"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private BiciteMultiplePickerPopupTabContent CreateTabContent(IRunningContext runningContext, bool designing, QueryOperation queryOperation, RequestedTabControl root)
        {
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(queryOperation.EntityName);

            BiciteMultiplePickerPopupTabContent tabContent = new BiciteMultiplePickerPopupTabContent(queryOperation);

            // 查询区
            HtmlDiv queryPanel = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Query)
                .SetDesignTitle("查询区域")
                .AppendTo<HtmlDiv>(tabContent.Controls);

            // 便捷查询条件
            ControlAnatomy.Create<NormalQueryPanel>(runningContext)
                .SetDynamicPresence(runningContext.Kernel.GetTypeId<NormalQueryPanelDynamicPresence>())
                .AppendTo(queryPanel.Controls);

            // 表格区
            HtmlDiv tableArea = ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(MdiPartCssName.Table)
                .SetDesignTitle("表格区")
                .AppendTo<HtmlDiv>(tabContent.Controls);
            if (ResponderExtension.IsHeight100())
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

            // 表格（多选勾选）
            new Table() { EnableRowChoice = true, Responsive = false }
                .SetReferencingPresence(bentityAppearance.EnsurePopupTableKey(runningContext))
                .AppendTo(responsiveContainer.Controls);

            // 分页条
            new PaginationNav()
                .SetReferencingPresence(PaginationNav.EnsureSnippetPresenceKey(runningContext))
                .AppendTo(tabContent.Controls);

            return tabContent;
        }
    }
}

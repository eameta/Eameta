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
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Mold;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("11096d03-cccd-4255-8181-7e871b62ec12")] //036d0911cdcc554281817e871b62ec12
    public sealed class NormalQueryPanelDynamicPresence : AbstractDynamicPresence<NormalQueryPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, NormalQueryPanel current)
        {
            if (!current.DataResource.Items.Contains<QueryConditions>(String.Empty))
            {
                return;
            }

            Kernel kernel = runningContext.Kernel;
            current.AddCss(QueryCssName.Query, QueryCssName.QueryCeiling);

            // 快捷查询以及按钮
            SimpleQueryAndButtonPanel queriesAndButtons = new SimpleQueryAndButtonPanel()
                .AddCss(QueryCssName.QuerySimple)
                .SetDesignTitle("快捷查询及按钮")
                .AppendTo<SimpleQueryAndButtonPanel>(current.Controls);

            // 简单查询面板
            new SimpleQueryPanel()
                .SetDynamicPresence(kernel.GetTypeId<SimpleQueryPanelDynamicPresence>())
                .AppendTo(queriesAndButtons.Controls);

            HtmlDiv buttonsCol = new HtmlDiv()
                .AddCss(QueryCssName.QueryButtons)
                .SetDesignTitle("按钮区")
                .AppendTo<HtmlDiv>(queriesAndButtons.Controls);
            // 查询
            new HtmlClientPostButton()
                .SetContent(kernel.Resource.GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, QueryCssName.QueryButtonPost)
                .AppendTo(buttonsCol.Controls);
            // 重置
            new HtmlClientResetButton()
                .SetContent(kernel.Resource.GetString(UsualText.ResetCondition))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, QueryCssName.QueryButtonReset)
                .AppendTo(buttonsCol.Controls);
            // 更多
            new HtmlClientMoreButton()
                {
                    Content = new EnumText(UsualText.More),
                    MoreText = new EnumText(UsualText.Collapse)
                }
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, QueryCssName.QueryButtonMore)
                .AppendTo(buttonsCol.Controls);

            // 高级查询
            //new OffcanvasToggler() { Target = ".full-queries" }
            //    .SetContent(kernel.Resource.GetString(UsualText.AdvancedQuery))
            //    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary)
            //    .AppendTo(buttonsCol.Controls);

            //CreateFullQueries(runningContext, designing, current.Controls);

            // 查询条件显示
            new QueryConditionsView()
                .AddCss(QueryCssName.QueryConditions, SpacingCssName.MT1)
                .AppendTo(current.Controls);
        }

        /// <summary>
        /// 高级查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="container"></param>
        private void CreateFullQueries(IRunningContext runningContext, bool designing, ControlCollection container)
        {
            Kernel kernel = runningContext.Kernel;

            Offcanvas offcanvas = new Offcanvas()
                .AddCss(OffcanvasCssName.Offcanvas, OffcanvasCssName.OffcanvasEnd, "full-queries")
                .AppendTo<Offcanvas>(container);

            HtmlDiv header = new HtmlDiv().AddCss(OffcanvasCssName.OffcanvasHeader).AppendTo<HtmlDiv>(offcanvas.Controls);

            new HtmlH5()
                .SetContent("高级查询")
                .AddCss(OffcanvasCssName.OffcanvasTitle)
                .AppendTo(header.Controls);

            new CloseButton() { DataBsDismiss = "offcanvas" }
                .AddCss(BtnCssName.BtnClose, TextCssName.TextReset)
                .AppendTo(header.Controls);

            HtmlDiv body = new HtmlDiv()
                .AddCss(OffcanvasCssName.OffcanvasBody)
                .AppendTo<HtmlDiv>(offcanvas.Controls);

            // 高级查询
            HtmlDiv queriesAndButtons = new HtmlDiv()
                .AddCss(QueryCssName.QueryFull)
                .SetDesignTitle("高级查询及按钮")
                .AppendTo<HtmlDiv>(body.Controls);

            new FullQueryPanel()
                .SetDynamicPresence(runningContext.Kernel.GetTypeId<FullQueryPanelDynamicPresence>())
                .AppendTo(queriesAndButtons.Controls);

            HtmlDiv buttonsCol = new HtmlDiv()
                .AddCss(QueryCssName.QueryButtons)
                .SetDesignTitle("按钮区")
                .AppendTo<HtmlDiv>(queriesAndButtons.Controls);
            // 查询
            new HtmlClientPostButton()
                .SetContent(kernel.Resource.GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(buttonsCol.Controls);
            // 重置
            new HtmlClientResetButton()
                .SetContent(kernel.Resource.GetString(UsualText.Reset))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary)
                .AppendTo(buttonsCol.Controls);
        }
    }
}

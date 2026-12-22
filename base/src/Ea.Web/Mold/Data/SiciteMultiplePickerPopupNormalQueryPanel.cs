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
using Ea.Data.Expressive.Normal;
using Ea.Globalization;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Normal;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8cf3f37c-061c-4789-94f7-a2b479126cbe")] //7cf3f38c1c06894794f7a2b479126cbe
    public sealed class SiciteMultiplePickerPopupNormalQueryPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            NormalQueryPanel normalQueryPanel = new NormalQueryPanel();
            Controls.Add(normalQueryPanel);

            normalQueryPanel.AddCss(QueryCssName.Query, QueryCssName.QueryCeiling);

            // 快捷查询以及按钮
            SimpleQueryAndButtonPanel queriesAndButtons = new SimpleQueryAndButtonPanel()
                .AddCss(QueryCssName.QuerySimple)
                .SetDesignTitle("快捷查询及按钮")
                .AppendTo<SimpleQueryAndButtonPanel>(normalQueryPanel.Controls);

            // 简单查询面板
            SimpleQueryPanel simpleQueryPanel = new SimpleQueryPanel().AppendTo<SimpleQueryPanel>(queriesAndButtons.Controls);
            string entityName = DataResource.Items.Get<QueryConditions>(String.Empty).GetSpec<Bentity>().EntityName;
            foreach (QueryItem queryItem in Service<IBentityQueryService>().Get(entityName).Items)
            {
                QueryItemControl control;
                if (QueryItemControlFactory.GetInstance(Kernel).TryCreate(Kernel, queryItem, out control))
                {
                    control.Inline = true;
                    if (!queryItem.IsShortcut)
                    {
                        control.AddCss(QueryCssName.QueryItemMore);
                    }
                    simpleQueryPanel.Controls.Add(control);
                }
            }

            HtmlDiv buttonsCol = new HtmlDiv()
                .AddCss(QueryCssName.QueryButtons)
                .SetDesignTitle("按钮区")
                .AppendTo<HtmlDiv>(queriesAndButtons.Controls);
            // 查询
            new HtmlClientPostButton()
                .SetContent(GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, QueryCssName.QueryButtonPost)
                .AppendTo(buttonsCol.Controls);
            // 重置
            new HtmlClientResetButton()
                .SetContent(new EnumText(UsualText.ResetCondition))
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

            // 查询条件显示
            new QueryConditionsView()
                .AddCss(QueryCssName.QueryConditions, SpacingCssName.MT1)
                .AppendTo(normalQueryPanel.Controls);
        }
    }
}

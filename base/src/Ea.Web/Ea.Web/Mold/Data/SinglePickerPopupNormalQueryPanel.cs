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
    [GuidAttribute("05289d03-8e5c-4e2b-8532-4bc36a10d5fd")] //039d28055c8e2b4e85324bc36a10d5fd
    public sealed class SinglePickerPopupNormalQueryPanel: Control, INamingContainer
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
                .SetContent(GetString(UsualText.ResetCondition))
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

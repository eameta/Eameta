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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Customization;
using Ea.Data;
using Ea.Meta;
using Ea.Web;
using Ea.Web.UI;

namespace Ea.Web.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("513a7f03-5410-4b25-bf55-cfe036dbb4e0")] //037f3a511054254bbf55cfe036dbb4e0
    public sealed class CustomItemDetail : AbstractCustomItemPage
    {
        private HtmlTextArea contentEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Detail0, GetString<CustomItem>());
            EnsureChildControls();

            CustomItem customItem = DataContext.Get<CustomItem>();
            contentEdit.InitialValue = customItem.Content;

            contentEdit.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            // 修改内容
            HtmlA.Create<CustomItemModify>(RunningContext, GetString(UsualText.Modify))
                .AddDataBinding<CustomItem>(delegate(AbstractHtmlA a, CustomItem metaItem)
                                                      {
                                                          a.AddParameter(PARAM_PATH, metaItem.Path);
                                                      })
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(head.Right);

            CreateDeleteButton(head.Right);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(UsualProperty.PATH));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(UsualProperty.PATH));

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(UsualProperty.ID));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(UsualProperty.ID));

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(UsualProperty.LENGTH));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(UsualProperty.LENGTH));

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(UsualProperty.HASH));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(UsualProperty.HASH));

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(nameof(MetaItem.Version)));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(nameof(MetaItem.Version)), Literal.OpenParen(),
                HtmlText.Eval<CustomItem>(nameof(CustomItem.VersionFriendlyName)), Literal.CloseParen());

            cellPanel.CreateFormTitleTop(GetPropertyString<CustomItem>(UsualProperty.CONTENT));
            cellPanel.CreateFormContent(contentEdit = new HtmlTextArea());
            contentEdit.AddStyle(HtmlStyle.Height, 500)
                .Attributes.Add(HtmlAttribute.ReadOnly, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private HtmlButton CreateDeleteButton(ControlCollection container)
        {
            HtmlButton button = new HtmlButton();
            container.Add(button);
            button.CssName.Add(BtnCssName.Btn, BtnCssName.BtnDanger);
            button.Content = GetString(UsualText.Delete);

            button.Submit +=
                delegate(object sender, ButtonEventArgs args)
                    {
                        HtmlButton btn = (HtmlButton) sender;
                        CustomItem customItem = btn.DataContext.Get<CustomItem>();
                        btn.RunningContext.Transact($"Delete custom item \"{customItem.Path}\".", trc =>
                        {
                            CustomAccessObject cao = trc.Actuator<CustomAccessObject>();
                            cao.Delete(customItem.Path);
                            trc.Service<ICustomService>().RemoveCache(customItem.Path);
                        });
                    };
            return button;
        }
    }
}

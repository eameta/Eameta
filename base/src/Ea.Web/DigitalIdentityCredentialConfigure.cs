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

using Ea.Authorization;
using Ea.Customization;
using Ea.Customization.Configuration;
using Ea.Web.Authorization;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 数字身份证书（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("8f9e9d03-d6be-4701-9baf-1e0dd91d67f0")] //039d9e8fbed601479baf1e0dd91d67f0
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DigitalIdentityCredentialConfigure: AbstractPageControl
    {
        OneDimCellPanel panel;
        private HtmlTextArea dicInput;
        private HtmlA importHyperlink;
        private Control[] importControls;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            current.Set(Kernel.Credential);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);

            current.Add<DigitalIdentityCredential>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            DigitalIdentityCredential dic = DataContext.Get<DigitalIdentityCredential>();
            if (dic.Verified)
            {
                if (dic.Level == ProductLevel.Trial)
                {
                    panel.AddCss(ColorCssName.TextInfo);
                }
                else if (dic.Commercial)
                {
                    panel.AddCss(ColorCssName.TextSuccess);
                    SetVisible(false, importControls);
                    importHyperlink.SetVisible(true);
                }
            }
            else if (dic.Level != ProductLevel.Free)
            {
                panel.AddCss(ColorCssName.TextDanger);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            importHyperlink = HtmlA.Create<DigitalIdentityCredentialImport>(RunningContext)
                .SetContent(GetString<DigitalIdentityCredentialImport>())
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .SetVisible(false)
                .AppendTo<HtmlA>(head.Right);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            panel = OneDimCellPanel.CreateOneGroupForm()
                .AppendTo<OneDimCellPanel>(body.Controls);

            // 当前平台证书
            panel.CreateFormGroup("当前平台证书");

            // 编号
            panel.CreateFormTitle(GetPropertyString<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Id)));
            panel.CreateFormContent(HtmlText.Eval<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Id)));

            // 发布时间
            panel.CreateFormTitle(GetPropertyString<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.DateTime)));
            panel.CreateFormContent(HtmlText.Eval<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.DateTime)));

            // 持有人
            panel.CreateFormTitle(GetPropertyString<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Licensee)));
            panel.CreateFormContent(HtmlText.Eval<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Licensee)));

            // 产品
            panel.CreateFormTitle(GetPropertyString<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Product)));
            panel.CreateFormContent(new HtmlDiv().AddDataBinding<DigitalIdentityCredential>((control, dic) =>
            {
                HtmlDiv div = control.As<HtmlDiv>();
                if (dic.Product == Kernel.ProductKey)
                {
                    div.SetContent(Kernel.SoftwareName);
                }
                else
                {
                    div.SetHtmlContent($"{dic.Product} <span class=\"badge text-bg-danger\">证书不匹配</span>");
                }
            }));

            // 等级
            panel.CreateFormTitle(GetPropertyString<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Level)));
            panel.CreateFormContent(HtmlText.EvalResource<DigitalIdentityCredential>(nameof(DigitalIdentityCredential.Level)));

            // 备注
            panel.CreateFormTitle(GetString(UsualText.Comment));
            panel.CreateFormContent(new HtmlDiv().AddDataBinding<DigitalIdentityCredential>((control, dic) =>
            {
                control.As<HtmlDiv>().SetHtmlContent(MarkdownUtil.ToHtml(control.RunningContext, Request, dic.GetLevelSpec()));
            }));

            // 导入平台证书
            importControls = new Control[3];

            importControls[0] = panel.CreateFormGroup("导入平台证书");
            importControls[1] = panel.CreateFormContent(dicInput = new HtmlTextArea() { Rows = 5 }.AddCss(DisplayCssName.DBlock).As<HtmlTextArea>()).SetColspan(2);

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);
            importControls[2] = buttonsBar;

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.Reload)
                .SetContent(GetString(UsualText.Import))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo<HtmlButton>(buttonsBar.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            Collect();
            string content = dicInput.GetPostBackValue();
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ValidatingException("请录入平台证书！");
            }
            content = content.Trim();
            Transact("导入平台证书", trc => Kernel.Properties.Credential.Register(trc, content));
        }
    }
}

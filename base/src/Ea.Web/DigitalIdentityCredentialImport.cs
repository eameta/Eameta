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
    /// 重新导入数字身份证书（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("c3199e03-2e36-4e23-959f-2fa81deef1a6")] //039e19c3362e234e959f2fa81deef1a6
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DigitalIdentityCredentialImport: AbstractPageControl
    {
        private HtmlTextArea dicInput;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm()
                .AppendTo<OneDimCellPanel>(body.Controls);

            // 导入平台证书
            panel.CreateFormGroup("重新导入平台证书");
            panel.CreateFormContent(dicInput = new HtmlTextArea() { Rows = 5 }.AddCss(DisplayCssName.DBlock).As<HtmlTextArea>()).SetColspan(2);

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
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

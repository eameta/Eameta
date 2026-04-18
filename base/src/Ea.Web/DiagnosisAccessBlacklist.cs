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
using System.Configuration;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Authorization;
using Ea.Web.Authorization;

namespace Ea.Web
{
    /// <summary>
    /// 诊断者黑名单（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("8ec79303-e1d7-4b86-b2fb-2de336962d9c")] //0393c78ed7e1864bb2fb2de336962d9c
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DiagnosisAccessBlacklist: AbstractPageControl
    {
        HtmlDiv filePathView;
        private HtmlTextArea textArea;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string filePath = Path.Combine(Util.GetConfigDirectory(), Program.DIAGNOSIS_ACCESS_BLACKLIST);
            string fileContent;
            try
            {
                if (File.Exists(filePath))
                {
                    fileContent = File.ReadAllText(filePath);
                }
                else
                {
                    fileContent = string.Empty;
                }
            }
            catch(Exception ex)
            {
                fileContent = EaException.MessageAndStack(ex); 
            }
            current.Set(nameof(DiagnosisAccessBlacklist), fileContent);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<string>(nameof(DiagnosisAccessBlacklist));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            filePathView.SetContent($"{Path.Combine(Util.GetConfigDirectory(), Program.DIAGNOSIS_ACCESS_BLACKLIST)}");
            textArea.InitialValue = DataContext.Get<string>(nameof(DiagnosisAccessBlacklist));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            body.Controls.Add((filePathView = new HtmlDiv()).AddCss(SpacingCssName.MB1, ColorCssName.TextBodyTertiary, TextCssName.Small));
            body.Controls.Add(textArea = new HtmlTextArea() { Rows = 28 }.AddCss(DisplayCssName.DBlock).As<HtmlTextArea>());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.Return)
                .SetContent(GetString(UsualText.Save))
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

            string fileContent = textArea.GetPostBackValue();
            Program.BatchModifyBlacklist(fileContent);
        }
    }
}

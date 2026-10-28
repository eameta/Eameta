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
using System.Diagnostics;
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
    /// 命令行工具（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("5fe59303-11a8-42ce-a744-d2cd6b399b00")] //0393e55fa811ce42a744d2cd6b399b00
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class Shell: AbstractPageControl
    {
        private HtmlTextArea commandInput;
        private HtmlDiv output;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            body.Controls.Add(commandInput = new HtmlTextArea() { Rows = 5 }.AddCss(DisplayCssName.DBlock)
                .AddAttribute("placeholder", "请输入命令").As<HtmlTextArea>());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Save))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo<HtmlButton>(buttonsBar.Right);

            body.Controls.Add(output = new HtmlDiv()
                .AddCss(BorderCssName.Border, BorderCssName.Rounded, SpacingCssName.P2, SpacingCssName.MT2, OverflowCssName.OverflowAuto, BgCssName.BgLight)
                .AddStyle(HtmlStyle.Height, 28)
                .As<HtmlDiv>());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            Collect();

            string command = commandInput.GetPostBackValue();
            (string standardOutput, string standardError) = ExecuteShellCommand(command);
            if (!string.IsNullOrEmpty(standardOutput))
            {
                output.SetHtmlContent(WebUtil.ToHtml(standardOutput));
            }
            else if (!string.IsNullOrEmpty(standardError))
            {
                output.SetHtmlContent(WebUtil.ToHtml(standardError));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static (string standardOutput, string standardError) ExecuteShellCommand(string command)
        {
            string fileName;
            string arguments;
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Unix:
                    fileName = "/bin/bash";
                    arguments = $"-c \"{command}\"";
                    break;

                case PlatformID.Win32NT:
                    fileName = "cmd.exe";
                    arguments = $"/c {command}";
                    break;

                default:
                    throw new NotSupportedException("平台不支持！");
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            string standardOutput, standardError;
            using (var process = Process.Start(startInfo))
            {
                standardOutput = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                standardError = process.StandardError.ReadToEnd();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Failed to backup database. Exit code: {process.ExitCode} {standardError}");
                }
            }

            return (standardOutput, standardError);
        }
    }
}

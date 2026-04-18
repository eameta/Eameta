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
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Customization;
using Ea.Web.Data;
using Ea.Web.Data.Maintain;
using Ea.Web.Deployment;
using Ea.Web.Logging;
using Ea.Web.Mold;
using Ea.Web.Scheduling;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 进程停止确认（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("c9a59003-0743-4a15-9dd6-3cadca7ce864")] //0390a5c94307154a9dd63cadca7ce864
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class HostStopConfirm: AbstractHostStopAndJump
    {
        HtmlInputCheckBox checkBox;
        HtmlButton button;
        HtmlSpan btnSpinner;
        HtmlSpan btnText;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            if (!checkBox.IsChecked())
            {
                button.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            // 提醒
            HtmlDiv alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertWarning));

            new HtmlH4()
                .SetContent("停止进程的风险告知")
                .AddCss(AlertCssName.AlertHeading, SpacingCssName.MB3)
                .AppendTo(alertPanel.Controls);

            new HtmlP()
                .SetContent("停止进程将彻底停止当前进程，虽然本平台的默认安装规则为自动启动，停止进程后会重新启动进程，但此重启动作依赖操作系统执行，该重启动作并不受平台控制，请知晓该风险！")
                .AppendTo(alertPanel.Controls);

            new HtmlHr().AppendTo(alertPanel.Controls);

            new HtmlP()
                .SetContent("如果仍然要停止进程，请勾选下面的确认框。另外，重启完成后，本页会自动刷新，进程标识及开始时间会有变化。")
                .AppendTo(alertPanel.Controls);

            new HtmlP()
                .SetContent($"进程标识：{Environment.ProcessId}（开始时间：{Process.GetCurrentProcess().StartTime}）")
                .AppendTo(alertPanel.Controls);

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            checkBox = new HtmlInputCheckBox();
            buttonsBar.AddToLeft(checkBox.WrapLabel("我已知晓停止进程的风险", false));

            button = new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                .SetIsShowClientId(true)
                .Append(btnSpinner = new HtmlSpan().AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE).AddCss(SpinnerCssName.SpinnerBorder, SpinnerCssName.SpinnerBorderSm, SpacingCssName.ME1).As<HtmlSpan>(),
                        btnText = new HtmlSpan().SetContent("立即停止进程").As<HtmlSpan>())
                .AppendTo<HtmlButton>(buttonsBar.Right);

            checkBox.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder("if(this.checked)")
                .JQuery(button).Append(".show(); else ").JQuery(button).Append(".hide();")
                .ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            btnSpinner.Style.Clear();
            button.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
            btnText.SetContent("正在停止进程");
            Register(UrlBuilder.Create<HostStopConfirm>(Kernel).ToAbsoluteUrl(RunningContext, Request));
        }
    }
}

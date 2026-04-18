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
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Security;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 访问本页来获取诊断身份
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>内核出于致命状态时，访问本页来获取诊断身份。</item>
    /// <item>安装后首次访问，此时内核处于致命状态，与前面相同。</item>
    /// <item>其它状态时，需要获取诊断身份时，访问本页。</item>
    /// </list>
    /// </remarks>
    [DesignIgnoreAttribute]
    [PageTypeAttribute(PageType.Mdi, FormType.Normal, PageStyle = PageStyle.None)]
    [GuidAttribute("0b999003-d279-4c38-b8f8-8c3f755c5125")] //0390990b79d2384cb8f88c3f755c5125
    internal sealed class Sos : AbstractKernelReleaseAndJump
    {
        const string JS = @"(function(funcName, codeInput, salt, button){
window[funcName] = function(){
  codeInput.val(Ea.Md5.hex_md5(codeInput.val() + salt));
  return true;
}
Ea.Pages.bindSubmitEvent(null, funcName);
})";

        HtmlText message;
        HtmlDiv inputGroup;
        HtmlInputString codeInput;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IPAddress address = Request.Client?.Ip;
            if (address == null || Principal.Current.IsInRole(SystemRoles.Diagnosticians)
                || Program.ContainsInBlacklist(Request.Client.Ip) || Program.GetDiagnosisCodeTryCount() >= 10)
            {
                // 无IP地址时，数据异常，跳转至首页
                // 或者当前身份已经是诊断者，无需处理，跳转至首页
                // IP处于黑名单时，跳转至首页
                // 诊断码尝试次数超过上限时，跳转至首页（防止换IP穷举攻击）
                HttpContext.Redirect(Kernel, UrlBuilder.Create<Default>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                return;
            }

            // 未设置诊断码时，根据内核状态做不同处理
            if (string.IsNullOrEmpty(Kernel.Properties.ConfigurationSection.Authentication.DiagnosisAccessCode))
            {
                // 内核处于致命状态时，直接把当前IP加入到诊断IP中
                if (Kernel.Status == KernelStatus.Fatal)
                {
                    Program.AddDiagnosisAccess(Request.Client.Ip, "内核致命状态且未设置诊断码时加入当前IP");
                    if (Kernel.ErrorType == KernelErrorType.DbConnNull)
                    {
                        // 数据库连接为空，属于新安装状态，进入应用基本配置页面
                        HttpContext.Redirect(Kernel, UrlBuilder.Create<AppConfig>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                    }
                    else
                    {
                        // 其它情况，进入控制面板
                        HttpContext.Redirect(Kernel, UrlBuilder.Create<ControlDesktop>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                    }
                }
                else
                {
                    // 内核处于非致命状态时，直接跳回首页
                    HttpContext.Redirect(Kernel, UrlBuilder.Create<Default>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                }
                return;
            }

            if (!IsPostBack)
            {
                // 非回发情况时，跳过等待回发
                message.Value = Resources.TypeRes_Ea_Web_Sos_InputCodeLabel;
                inputGroup.Visible = true;
                return;
            }

            EnsureChildControls();

            // 比较输入的诊断码
            string expectInput = HashUtil.Compute(HashType.Md5, BinaryFormatType.Hex, Kernel.Properties.ConfigurationSection.Authentication.DiagnosisAccessCode + Request.Client.Ip.ToString());
            if (codeInput.GetCurrentValue() == expectInput)
            {
                // 诊断码匹配，设置当前IP为诊断IP，重启并跳转到控制面板
                Program.AddDiagnosisAccess(Request.Client.Ip, "通过诊断码加入当前IP");
                if (Kernel.ErrorType == KernelErrorType.DbConnNull)
                {
                    // 数据库连接为空，属于新安装状态，进入应用基本配置页面
                    Register(UrlBuilder.Create<AppConfig>(Kernel).ToAbsoluteUrl(RunningContext, Request), false);
                }
                else
                {
                    // 其它情况
                    if (MetaUtil.IsEmpty(RunningContext))
                    {
                        // 进入初始化向导
                        Register(UrlBuilder.Create<GetStarted>(Kernel).ToAbsoluteUrl(RunningContext, Request), false);
                    }
                    else
                    {
                        // 进入控制面板
                        Register(UrlBuilder.Create<ControlDesktop>(Kernel).ToAbsoluteUrl(RunningContext, Request), false);
                    }
                }
                return;
            }
            else
            {
                // 诊断码不匹配
                // IP加入黑名单
                Program.AddBlacklist(Request.Client.Ip);
                Program.AddDiagnosisCodeTryCount();
                HttpContext.Redirect(Kernel, UrlBuilder.Create<Default>(Kernel).ToAbsoluteUrl(RunningContext, Request));
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            new InbuiltCss("html,body,main,form{height:100%} body{background-color: #f6f6f6;}")
                .AppendTo(Controls);

            HtmlDiv container = new HtmlDiv();
            Controls.Add(container);
            container.AddCss(DisplayCssName.DFlex, SizingCssName.W100, SizingCssName.H100, FlexCssName.JustifyContentCenter, FlexCssName.AlignItemsCenter);

            HtmlDiv panel = new HtmlDiv();
            container.Controls.Add(panel);
            panel.AddCss(SpacingCssName.P3, SpacingCssName.PX4, BorderCssName.Rounded2, ShadowCssName.Shadow, BgCssName.BgWhite);

            new HtmlDiv()
                .Append(message = new HtmlText(Resources.TypeRes_Ea_Web_Sos_Message))
                .AppendTo(panel.Controls);

            inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup, SpacingCssName.MT2)
                .SetVisible(false)
                .AppendTo<HtmlDiv>(panel.Controls);

            codeInput = new HtmlInputString() { IsFocus = true, IsShowClientId = true }
                .AppendTo<HtmlInputString>(inputGroup.Controls);

            HtmlButton button = new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Ok))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .SetIsShowClientId(true)
                .AppendTo<HtmlButton>(inputGroup.Controls);

            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                .String($"{ClientId}_OnSubmit")
                .Comma().JQuery(codeInput)
                .CommaString(Request.Client.Ip.ToString())
                .Comma().JQuery(button)
                .Append(");"));
        }
    }
}

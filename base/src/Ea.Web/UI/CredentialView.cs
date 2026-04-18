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

using Ea.Deployment;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
public sealed class CredentialView: Control
{
    readonly HtmlSpan span;

    /// <summary>
    /// 
    /// </summary>
    public CredentialView()
    {
        Controls.Add(span = new HtmlSpan());
        span.AddCss(BadgeCssName.Badge);
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        DigitalIdentityCredential dic = Kernel.Credential;
        if (dic.Commercial)
        {
            // 已购买商业证书
            span.AddCss(BgCssName.TextBgSuccess);
            span.SetContent($"{GetString(dic.Level)} | 已通过正版验证");
            span.DataToggleType = DataToggle.Tooltip;
            span.AddAttribute("data-bs-html", "true");
            span.AddAttribute("data-bs-custom-class", "tooltip-start tooltip-20");
            span.AddAttribute(HtmlAttribute.Title, MarkdownUtil.ToHtml(RunningContext, Request, dic.GetBrief(Kernel)));
        }
        else
        {
            if (dic.Level == ProductLevel.Free)
            {
                // 开源时看应用包上的证书
                DigitalIdentityCredentialSlim dicSlim = ApplicationSpecification.GetInstance(RunningContext).Credential;
                if (dicSlim.Verified)
                {
                    // 应用包有商业证书
                    span.AddCss(BgCssName.TextBgSuccess);
                    span.SetContent($"已通过正版校验 | 应用包由{GetString(dicSlim.Licensee)}发布");
                }
                else
                {
                    // 应用包无商业证书
                    span.AddCss(BgCssName.TextBgSecondary);
                    span.SetContent($"{GetString(ProductLevel.Free)} | 仅限非商业用途");
                }
            }
            else if (dic.Level == ProductLevel.Trial)
            {
                // 开启的设计权限时自动变成体验版
                span.AddCss(BgCssName.TextBgSecondary);
                span.SetContent($"{GetString(dic.Level)} | 仅限非商业用途");
            }
            else
            {
                // 异常情况（如：签名校验未通过的商业版本）
                span.AddCss(BgCssName.TextBgDanger);
                span.SetContent($"{GetString(dic.Level)} | 未通过正版验证");
            }
        }
    }
}

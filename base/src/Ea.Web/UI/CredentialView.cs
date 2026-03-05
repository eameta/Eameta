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

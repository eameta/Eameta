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

        DigitalIdentityCredential dic = Kernel.Properties.Credential.Credential;
        if (dic.Verified)
        {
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
                ApplicationSpecification applicationSpecification = MetaUtil.GetSingleton<ApplicationSpecification>(RunningContext);
                DigitalIdentityCredentialSlim dicSlim = applicationSpecification.Credential;
                if (dicSlim.Verified)
                {
                    span.AddCss(BgCssName.TextBgSuccess);
                    span.SetContent($"应用包由{GetString(dicSlim.Licensee)}发布");
                }
                else
                {
                    span.AddCss(BgCssName.TextBgSecondary);
                    span.SetContent($"{GetString(ProductLevel.Free)} | 应用包由{GetString(dicSlim.Licensee)}发布");
                }
            }
            else
            {
                span.AddCss(BgCssName.TextBgDanger);
                span.SetContent($"{GetString(dic.Level)} | 未通过正版验证");
            }
        }
    }
}

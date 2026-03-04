using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authorization.Analysis.ByUser;

/// <summary>
/// 
/// </summary>
internal sealed class UserRoleModuleAuthorAnalysis: Control, INamingContainer
{
    HtmlDiv card;
    HtmlDiv cardHeader;

    /// <summary>
    /// 
    /// </summary>
    public UserRoleModuleAuthorAnalysis(): base(DataResourceCreatingType.Inherit)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        current.Set<IRight>(parent.Get<RoleRight>());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.Add<IRight>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();

        Module module = DataContext.Get<Module>();
        IRight right = DataContext.Get<IRight>();
        RoleRight roleRight = (RoleRight)right;
        string roleToken;
        Inquiry.TryGetToken(RunningContext, roleRight.RoleKey, out roleToken);
        if (string.IsNullOrEmpty(roleToken))
        {
            roleToken = roleRight.RoleKey.ToString();
        }
        else
        {
            roleToken = $"{GetBentity(roleRight.RoleKey.EntitySn).DisplayName.Get(RunningContext)}/{roleToken}";
        }

        cardHeader.SetContent(roleToken);
        if (right.Check(module.Id))
        {
            card.AddCss(BorderCssName.BorderSuccess);
            cardHeader.AddCss(BgCssName.BgSuccessSubtle, ColorCssName.TextSuccess);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        card = new HtmlDiv()
            .AddCss(CardCssName.Card)
            .AppendTo<HtmlDiv>(new HtmlDiv().AddCss(LayoutCssName.Col).AppendTo(Controls).Controls);

        cardHeader = new HtmlDiv()
            .AddCss(CardCssName.CardHeader)
            .AppendTo<HtmlDiv>(card.Controls);

        new HtmlDiv()
            .AddCss(CardCssName.CardBody)
            .Append(new ModuleAuthorAnalysis())
            .AppendTo(card.Controls);
    }
}

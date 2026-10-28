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

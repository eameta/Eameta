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
internal sealed class UserModuleAuthorAnalysis: Control, INamingContainer
{
    HtmlDiv card;
    HtmlDiv cardHeader;
    HtmlSpan title;
    HtmlA link;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();

        Module module = DataContext.Get<Module>();
        IRight right = DataContext.Get<IRight>();

        title.SetContent(module.DisplayName.Get(RunningContext));
        if (right.Check(module.Id))
        {
            card.AddCss(BorderCssName.BorderSuccess);
            cardHeader.AddCss(BgCssName.BgSuccessSubtle);
            title.AddCss(ColorCssName.TextSuccess);
            link.SetResponder<UserRolesAuthorAnalysis>()
                .AddParameter(UserRolesAuthorAnalysis.PARAM_USER_KEY, DataContext.Get<DataKey>())
                .AddParameter(UserRolesAuthorAnalysis.PARAM_MODULE, module.Id)
                .SetTarget(AnchorTarget.Modal)
                .SetModalSize(ModalSize.ExtraLarge)
                .SetContent("角色分布");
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
            .AddCss(DisplayCssName.DFlex, FlexCssName.JustifyContentBetween)
            .Append(title = new HtmlSpan())
            .Append(link = new HtmlA())
            .AppendTo(cardHeader.Controls);

        new HtmlDiv()
            .AddCss(CardCssName.CardBody)
            .Append(new ModuleAuthorAnalysis())
            .AppendTo(card.Controls);
    }
}

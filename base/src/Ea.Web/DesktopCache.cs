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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Caching;
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("dde79b03-7536-495d-8819-1027e21b1d43")] //039be7dd36755d4988191027e21b1d43
public sealed class DesktopCache : AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        current.SetMulti(Kernel.DataCache.GetLatestN());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<CacheItemInfo>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        PageSubtitle = $"缓存数{Kernel.DataCache.Count}";
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
        HtmlButton.CreatePrimary("清空缓存")
            .SetFollowupAction(ButtonFollowupAction.None)
            .AddSubmit(delegate
            {
                Kernel.DataCache.Clear();
            })
            .AppendTo(head.Right);

        HtmlDiv body = new HtmlDiv()
            .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
            .SetIsShowClientId(true)
            .AppendTo<HtmlDiv>(Controls);

        Table table = Table.CreateFirst().AppendTo<Table>(body.Controls);
        table.Responsive = false;

        table.ColumnEval<CacheItemInfo>(nameof(CacheItemInfo.AddAt), nameof(CacheItemInfo.AddAt));
        table.ColumnEval<CacheItemInfo>(nameof(CacheItemInfo.Key), nameof(CacheItemInfo.Key));
        table.ColumnEval<CacheItemInfo>(nameof(CacheItemInfo.Size), nameof(CacheItemInfo.Size));
        table.ColumnEval<CacheItemInfo>(nameof(CacheItemInfo.Tags), nameof(CacheItemInfo.InspectTags));
    }
}

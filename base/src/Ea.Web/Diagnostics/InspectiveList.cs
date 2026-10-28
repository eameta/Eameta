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
using Ea.Caching;
using Ea.Data;
using Ea.Diagnostics;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Diagnostics;

/// <summary>
/// 
/// </summary>
[PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[Guid("fde79b03-a2e0-4702-9ff8-2e8a3b799d89")] //039be7fde0a202479ff82e8a3b799d89
public sealed class InspectiveList: AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        current.SetMulti(DiagnosisManager.GetManager(Kernel).GetAll());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<IInspective>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = new HtmlDiv()
            .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
            .SetIsShowClientId(true)
            .AppendTo<HtmlDiv>(Controls);

        Table grid = Table.CreateFirst();
        body.Controls.Add(grid);
        grid.Responsive = false;

        grid.ColumnHtmlA<IInspective>(GetString(UsualText.Type), delegate (HtmlA a, IInspective diagnosis)
        {
            a.Content = diagnosis.GetType().FullName;
            a.SetResponder<InspectiveView>()
                .AddParameter(InspectiveView.PARAM_TYPE, diagnosis.GetType());
        });
    }
}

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
using Ea.Extensive;
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Ea.Web.Extensive;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[Guid("f5e79b03-1054-4e72-b8dd-0117ebe7b321")] //039be7f55410724eb8dd0117ebe7b321
public sealed class Addins: AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        List<Addin> addins = new List<Addin>(Kernel.Addin.Addins);
        addins.Sort((addin1, addin2) =>
        {
            if (addin1.IsDefault != addin2.IsDefault)
            {
                return addin1.IsDefault ? -1 : 1;
            }
            return string.CompareOrdinal(addin1.Title, addin2.Title);
        });
        current.SetMulti(addins);
        current.SetMulti(CUtil.Convert(addins, addin => addin.AssemblyName));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<Addin>().AddMulti<AssemblyName>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        body.Controls.Add(new AddinListView());
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class AddinListView : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table grid = Table.CreateFirst();
            Controls.Add(grid);

            grid.ColumnEval<AssemblyName>(GetString(UsualText.Name), nameof(AssemblyName.Name));
            grid.ColumnBoolean<Addin>(GetString(UsualText.Default), nameof(Addin.IsDefault), BooleanMeaning.YesNo, BgCssName.BgPrimary, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);
            grid.ColumnEval<Addin>(GetString(UsualText.Version), nameof(Addin.Version));
            grid.ColumnEvalResource<Addin>(GetString(UsualText.Type), nameof(Addin.AddinTypes));
            grid.ColumnText(GetString(UsualText.Timeconsuming), delegate (HtmlText htmlText, Addin addin) { htmlText.Value = Formatter.TimeSpanLocal(addin.TimeConsuming, TimeUnit.Millisecond, 0); }).AddAllCss(TextCssName.TextEnd);
            grid.ColumnEval<Addin>(GetString(UsualText.Id), nameof(Addin.Id));
            // 文件路径，采用更简洁的相对路径
            grid.ColumnWith<HtmlText>(GetString(UsualText.FilePath), htmlText =>
            {
                string basePath = Util.GetConfigDirectory();
                htmlText.AddDataBinding<Addin>((control, addin) =>
                {
                    control.As<HtmlText>().Value = Path.GetRelativePath(basePath, addin.FileName);
                });
            });
        }
    }
}

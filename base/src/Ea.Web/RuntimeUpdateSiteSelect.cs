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
using Ea.Customization;
using Ea.Meta;
using Ea.Net;
using Ea.Web.Authorization;
using Ea.Web.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 运行库升级（选择升级站点）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [QueryString(PARAM_VERSION, typeof(Version), true)]
    [GuidAttribute("cf7f9e03-ff1b-47d7-8586-1b41cc604e08")] //039e7fcf1bffd74785861b41cc604e08
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Responsive.PageStyle.FluidHeight100R)]
    internal sealed class RuntimeUpdateSiteSelect: AbstractPageControl
    {
        /// <summary>
        /// 目标版本
        /// </summary>
        internal const string PARAM_VERSION = "v";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            EaConfigurationSection ecs = Kernel.Properties.ConfigurationSection;
            Version version = QueryString.Get<Version>(PARAM_VERSION);

            IServiceProvider serviceProvider = HttpContext.RequestServices;
            using var scope = serviceProvider.CreateScope();
            var urlCheckHelper = serviceProvider.GetRequiredService<IUrlCheckHelper>();

            var updater = new RuntimePackageUpdater(ecs.Beta, ecs.Debug, version);
            List<RuntimeSite> sites = updater.GetRuntimeSites(Kernel, urlCheckHelper);
            current.SetMulti(sites);
            current.Set(updater);

            List<string> sources = new List<string>();
            foreach (RuntimeSite runtimeSite in sites)
            {
                sources.Add(new RuntimePackageUpdater(ecs.Beta, ecs.Debug, version, site: runtimeSite.Url).GetSourceUrl());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<RuntimeSite>().Add<RuntimePackageUpdater>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(FlexCssName.FlexGrow1, DisplayCssName.DFlex, FlexCssName.FlexColumn, SpacingCssName.MXAuto).SetStyleWidthRem(80);

            // 提醒
            HtmlDiv alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertPrimary));

            new HtmlP()
                .SetHtmlContent($"请选择运行库的下载站点（{QueryString.Get<Version>(PARAM_VERSION)}）")
                .AddCss(SpacingCssName.MB0)
                .AppendTo(alertPanel.Controls);

            Table grid = Table.CreateFirst();
            grid.Responsive = false;
            body.Controls.Add(grid);

            grid.ColumnEval<RuntimeSite>(GetString(UsualText.Name), nameof(RuntimeSite.Name));
            grid.ColumnEval<RuntimeSite>(GetString(UsualText.Url), nameof(RuntimeSite.Url));
            grid.ColumnWith<HtmlSpan>(string.Empty, htmlSpan =>
            {
                htmlSpan.AddCss(BadgeCssName.Badge);
                htmlSpan.AddDataBinding<RuntimeSite>((control, runtimeSite) =>
                {
                    HtmlSpan span = control.As<HtmlSpan>();
                    if (runtimeSite.IsAvailable)
                    {
                        string text = $"{span.GetString(UsualText.Valid)} | {runtimeSite.DownloadSpeedKbPerSec} KB/s";
                        span.SetContent(text).AddCss(BgCssName.TextBgSuccess);
                    }
                    else
                    {
                        span.SetContent(span.GetString(UsualText.Invalid)).AddCss(BgCssName.TextBgDanger);
                    }
                });
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 10);

            grid.ColumnWith<HtmlA>(string.Empty, htmlA =>
            {
                htmlA.AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
                htmlA.AddDataBinding((dataContext, a) =>
                {
                    RuntimeSite runtimeSite = dataContext.Get<RuntimeSite>();
                    RuntimePackageUpdater updater = dataContext.Get<RuntimePackageUpdater>();
                    a.SetContent(a.GetString(UsualText.SelectIt));
                    a.SetResponder<RuntimeUpdateConfirm>()
                     .AddParameter(RuntimeUpdateConfirm.PARAM_VERSION, updater.Version)
                     .AddParameter(RuntimeUpdateConfirm.PARAM_SITE, runtimeSite.Url)
                     .AddParameter(RuntimeUpdateConfirm.PARAM_PROCESS, Kernel.ProcessId);
                    a.Visible = runtimeSite.IsAvailable;
                });
            })
                .AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 8);
        }
    }
}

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
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 运行库升级
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("92b89103-a208-4776-bb2b-358ab795d1d2")] //0391b89208a27647bb2b358ab795d1d2
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class RuntimeUpdate: AbstractPageControl
    {
        HtmlSelect<Version> toVersionSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            RuntimePackageUpdater runtimePackageUpdater = Program.PeepUpdate();
            if (runtimePackageUpdater != null)
            {
                // 正在升级中，跳转到升级页面
                HttpContext.WriteJson4Redirect(UrlBuilder.Create<RuntimeUpdateConfirm>(Kernel)
                    .Add(RuntimeUpdateConfirm.PARAM_VERSION, runtimePackageUpdater.Version)
                    .Add(RuntimeUpdateConfirm.PARAM_SITE, runtimePackageUpdater.Site)
                    .Add(RuntimeUpdateConfirm.PARAM_PROCESS, Environment.ProcessId)
                    .Add(RuntimeUpdateConfirm.PARAM_CONTINUE, true)
                    .ToAbsoluteUrl(RunningContext, Request));
                return;
            }

            EnsureChildControls();

            EaConfigurationSection ecs = Kernel.Properties.ConfigurationSection;
            List<Version> versions = new RuntimePackageUpdater(ecs.Beta, ecs.Debug, Kernel.Version).GetRuntimeVersions(Kernel);
            foreach (Version version in versions)
            {
                string group;
                if (version > Kernel.Version)
                {
                    group = "新版本";
                }
                else if (version < Kernel.Version)
                {
                    group = "历史版本";
                }
                else
                {
                    group = "当前版本";
                }
                toVersionSelect.AddOption(version.ToString(), version, group);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(80);

            // 提醒
            HtmlDiv alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertPrimary));

            new HtmlP()
                .SetContent("请选择要升级至的目标版本，然后点击【下一步】")
                .AddCss(SpacingCssName.MB0)
                .AppendTo(alertPanel.Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm()
                .AppendTo<OneDimCellPanel>(body.Controls);

            // 开发版
            cellPanel.CreateFormTitle("开发版");
            cellPanel.CreateFormContent(new BooleanBadge()
            {
                Value = Kernel.Properties.ConfigurationSection.Beta,
                TrueColor = Ea.UI.ColorType.Warning,
                FalseColor = Ea.UI.ColorType.Success
            });

            // 调试版
            cellPanel.CreateFormTitle("调试版");
            cellPanel.CreateFormContent(new BooleanBadge()
            {
                Value = Kernel.Properties.ConfigurationSection.Debug,
                TrueColor = Ea.UI.ColorType.Warning,
                FalseColor = Ea.UI.ColorType.Success
            });

            // 当前运行库版本
            cellPanel.CreateFormTitle("当前运行库版本");
            cellPanel.CreateFormContent(new HtmlText(Kernel.Version.ToString()));

            //升级至
            cellPanel.CreateFormTitle("升级至");
            cellPanel.CreateFormContent(toVersionSelect = new HtmlSelect<Version>());
            toVersionSelect.NonselectOptionEnable = true;
            toVersionSelect.EnhancePluginEnable = true;
            toVersionSelect.SortEnable = false;

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.NextStep))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                .SetIsShowClientId(true)
                .AppendTo<HtmlButton>(buttonsBar.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            if (toVersionSelect.TryGetPostBackValue(out Version toVersion))
            {
                HttpContext.Redirect(Kernel, UrlBuilder.Create<RuntimeUpdateSiteSelect>(Kernel)
                    .Add(RuntimeUpdateConfirm.PARAM_VERSION, toVersion)
                    .Add(RuntimeUpdateConfirm.PARAM_PROCESS, Kernel.ProcessId).ToAbsoluteUrl(RunningContext, Request));
            }
            else
            {
                throw new ValidatingException("请选择运行库版本！");
            }
        }
    }
}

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

using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Authorization;
using Ea.Web.Customization;
using Ea.Web.Data.Maintain;
using Ea.Web.Deployment;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using Ea.Web.Logging;
using Ea.Web.Mold;
using Ea.Web.Scheduling;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("ded57403-9ca8-4866-a827-cb8e14246d55")] //0374d5dea89c6648a827cb8e14246d55
    [PageTypeAttribute(PageType.Mdi, FormType.None)]
    public sealed class ControlDesktop: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageSubtitle = Kernel.Version.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MS3);

            // 内核异常提醒
            HtmlDiv alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertDanger).SetVisible(Kernel.Status != KernelStatus.Normal));
            alertPanel.Append(new HtmlText($"内核状态为{GetString(Kernel.Status)}，请根据异常信息进行修复！"));

            // 提醒重启进程
            HtmlDiv alert2Panel = new HtmlDiv();
            body.Append(alert2Panel.AddCss(AlertCssName.Alert, AlertCssName.AlertWarning).SetVisible(Kernel.Addin.Hash != Program.AddinsHash));
            alert2Panel.Append(new HtmlText("加载插件发生变化，请重启进程！"));

            // 无用户提醒
            HtmlDiv noUserPanel = new HtmlDiv();
            body.Append(noUserPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertInfo).SetVisible(Principal.Current.Identity.UserKey.IsEmpty));
            noUserPanel.Append(new HtmlText("当前会话无用户，部分依赖用户身份的功能不可用！"));

            // 日常运维
            CreateHeader(body.Controls, "日常运维", "配置和数据的查看和日常维护");
            HtmlP maintenanceP = new HtmlP();
            body.Controls.Add(maintenanceP.AddStyle("line-height", "2.75rem"));
            // 系统
            CreateHyperlink<Sys>(maintenanceP.Controls, GetString<Sys>());
            // 配置
            CreateHyperlink<DesktopEaConfiguration>(maintenanceP.Controls, GetString<DesktopEaConfiguration>());
            // 数据库
            CreateHyperlink<DatabaseDesktop>(maintenanceP.Controls, GetString<DatabaseDesktop>())
                .AddDataBinding((dataContext, htmlA) =>
                {
                    if (DatabaseDesktop.HasException(htmlA.RunningContext))
                    {
                        htmlA.AddCss(BtnCssName.BtnOutlineWarning);
                    }
                });
            // 缓存
            CreateHyperlink<DesktopCache>(maintenanceP.Controls, GetString<DesktopCache>());
            // 插件
            CreateHyperlink<Addins>(maintenanceP.Controls, GetString<Addins>());
            // 诊断
            CreateHyperlink<InspectiveList>(maintenanceP.Controls, GetString<InspectiveList>());
            CreateHyperlink<ServiceDesk>(maintenanceP.Controls, "服务")
                .AddDataBinding((dataContext, htmlA) =>
                {
                    switch (htmlA.Kernel.Services.GetAllStatus())
                    {
                        case Ea.Service.ServiceStatus.Error:
                            htmlA.AddCss(BtnCssName.BtnOutlineDanger);
                            break;

                        case Ea.Service.ServiceStatus.Warn:
                            htmlA.AddCss(BtnCssName.BtnOutlineWarning);
                            break;
                    }
                });
            CreateHyperlink<JobList>(maintenanceP.Controls, "调度任务");
            CreateHyperlink<EdataMaintenance>(maintenanceP.Controls, "数据维护");
            CreateHyperlink<CustomItemList>(maintenanceP.Controls, "客制化数据");
            CreateHyperlink<Docs>(maintenanceP.Controls, "文档");

            // 日志
            CreateHeader(body.Controls, "日志", "各种类型日志查看");
            HtmlP logP = new HtmlP();
            body.Controls.Add(logP.AddStyle("line-height", "2.75rem"));
            CreateHyperlink<AuditList>(logP.Controls, GetString<AuditList>());
            CreateHyperlink<RequestLogList>(logP.Controls, "请求日志");
            CreateHyperlink<SqlLogList>(logP.Controls, "SQL日志");
            CreateHyperlink<PerformanceLogList>(logP.Controls, "性能日志");
            CreateHyperlink<LogList>(logP.Controls, "常规日志");

            // 平台维护
            CreateHeader(body.Controls, "平台维护", "平台维护相关功能，包括应用包导入、许可证管理等高风险功能（需要诊断者身份）");
            HtmlP applicationP = new HtmlP();
            body.Controls.Add(applicationP.AddStyle("line-height", "2.75rem"));
            CreateHyperlink<ApplicationPackageImportUpload>(applicationP.Controls, "应用包导入");
            CreateHyperlink<DigitalIdentityCredentialConfigure>(applicationP.Controls, "正版注册");
            CreateHyperlink<AppConfig>(applicationP.Controls, "应用基本配置");
            CreateHyperlink<Log4NetConfig>(applicationP.Controls, "日志配置");
            CreateHyperlink<RuntimeUpdate>(applicationP.Controls, "运行库升级");
            CreateHyperlink<HostStopConfirm>(applicationP.Controls, "进程重启");
            CreateHyperlink<Shell>(applicationP.Controls, "命令行");
            CreateHyperlink<BackupDb>(applicationP.Controls, "数据库备份")
                .SetVisible(BackupDb.IsSupport(RunningContext));
            CreateHyperlink<DiagnosisAccessWhitelist>(applicationP.Controls, "诊断白名单");
            CreateHyperlink<DiagnosisAccessBlacklist>(applicationP.Controls, "诊断黑名单");
            CreateHyperlink<Sos>(applicationP.Controls, "进入诊断")
                .SetEnableHistory(false)
                .SetVisible(!Principal.Current.IsInRole(SystemRoles.Diagnosticians));

            // 设计
            CreateHeader(body.Controls, "设计", "设计入口");
            HtmlP designP = new HtmlP();
            body.Controls.Add(designP);
            // 警告信息区
            HtmlDiv designableAlert = new HtmlDiv();
            designP.Controls.Add(designableAlert);
            designableAlert.AddCss(AlertCssName.Alert, AlertCssName.AlertWarning)
                .AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    HtmlDiv div = control.As<HtmlDiv>();
                    if (!control.Kernel.Properties.ConfigurationSection.Designable)
                    {
                        div.SetContent("由于应用基本配置未开启设计功能，当前设计功能已禁用。");
                    }
                    else if (control.Kernel.DesignStoreType == MetaStoreType.None)
                    {
                        div.SetContent("由于未配置可用的设计等级（DesignStoreType），当前设计功能已禁用。");
                    }
                    else if (GetDesignEntryType(control.Kernel) == null)
                    {
                        div.SetContent("由于插件加载未设置加载设计插件，当前设计功能已禁用。");
                    }
                    else
                    {
                        div.Visible = false;
                    }
                });
            CreateDesignEntry(designP.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="heading"></param>
        /// <param name="subtitle"></param>
        private void CreateHeader(ControlCollection container, string heading, string subtitle)
        {
            container.Add(Create<HtmlH5>(new HtmlText(heading), Literal.Space(), Create<HtmlSmall>(new HtmlText(subtitle)).AddCss(ColorCssName.TextBodyTertiary, TextCssName.FontSize6)).AddCss(SpacingCssName.MT4));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="container"></param>
        /// <param name="text"></param>
        private HtmlA CreateHyperlink<T>(ControlCollection container, string text)
        {
            HtmlA hyperlink = new HtmlA();
            container.Add(hyperlink);
            hyperlink.CssName.Add(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            hyperlink.Content = text;
            hyperlink.SetResponder<T>();
            hyperlink.SetSpaceBehind(true);
            return hyperlink;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private void CreateDesignEntry(ControlCollection container)
        {
            new HtmlA().AppendTo<HtmlA>(container)
                .AddDataBinding(delegate(DataContext dataContext, AbstractHtmlA a)
                                         {
                                             if (!a.Kernel.DesignAvailable)
                                             {
                                                 a.Visible = false;
                                                 return;
                                             }

                                             Type respondentType = GetDesignEntryType(Kernel);
                                             if (respondentType == null)
                                             {
                                                 a.Visible = false;
                                                 return;
                                             }
                                             a.SetResponder(respondentType);
                                         })
                .SetContent("应用设计")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static Type GetDesignEntryType(Kernel kernel)
        {
            IList<Type> types = kernel.Extension.SimpleClass(AddinTypes.Web, typeof(IDesignEntry)).Types;
            if (types.Count == 0)
            {
                return null;
            }
            return types[0];
        }
    }
}

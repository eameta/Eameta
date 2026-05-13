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
using Ea.Extensive;
using Ea.Meta;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Css;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("edd67403-6b82-427a-9146-5169a2e40940")] //0374d6ed826b7a4291465169a2e40940
public sealed class Sys: AbstractPageControl
{
    OneDimCell[] statusMoreCells = new OneDimCell[2];

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();
        if (Kernel.Status == KernelStatus.Normal)
        {
            SetVisible(false, statusMoreCells);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        OneDimCellPanel panel = OneDimCellPanel.CreateTwoGroupForm()
            .AppendTo<OneDimCellPanel>(body.Controls);

        // 软件信息
        panel.CreateFormGroup("软件信息");

        panel.CreateFormTitle("软件名");
        panel.CreateFormContent(new HtmlText(Kernel.SoftwareName));

        panel.CreateFormTitle("软件名（英文）");
        panel.CreateFormContent(new HtmlText(Kernel.SoftwareEnglishName));

        panel.CreateFormTitle("软件版本");
        panel.CreateFormContent(new HtmlText(Kernel.Version));

        // 正版证书
        panel.CreateFormTitle(GetString<DigitalIdentityCredential>());
        panel.CreateFormContent(new CredentialView());

        // 应用
        panel.CreateFormTitle(GetString(MetaStoreType.Basic));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Basic));

        panel.CreateFormTitle(GetString(MetaStoreType.Special));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Special));

        panel.CreateFormTitle(GetString(MetaStoreType.Implement));
        panel.CreateFormContent(new MetaStorageView(MetaStoreType.Implement));

        // 启动前错误
        panel.CreateFormTitle("启动前错误");
        panel.CreateFormContent(new HtmlText(Program.Error));


        // 操作系统
        panel.CreateFormGroup("操作系统");

        panel.CreateFormTitle("操作系统版本");
        panel.CreateFormContent(new HtmlText(Util.GetOsInfo())).SetColspan(3);

        panel.CreateFormTitle("服务器名称");
        panel.CreateFormContent(new Literal(Environment.MachineName));

        panel.CreateFormTitle("CPU数量");
        panel.CreateFormContent(new HtmlText(Environment.ProcessorCount));

        panel.CreateFormTitle(".NET版本");
        panel.CreateFormContent(new HtmlText(Environment.Version), new HtmlText(" / "), new HtmlText(Util.GetVersion(typeof(Int32).Assembly)));

        // Mac地址
        panel.CreateFormTitle("Mac地址");
        panel.CreateFormContent(new HtmlText().AddDataBinding((dataContext, control) =>
        {
            HtmlText htmlText = control.As<HtmlText>();
            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
                // 遍历网络接口
                List<string> macs = new List<string>();
                foreach (var networkInterface in networkInterfaces)
                {
                    // 获取MAC地址
                    byte[] macBytes = networkInterface.GetPhysicalAddress().GetAddressBytes();
                    if (macBytes.All(@byte => @byte == byte.MinValue))
                    {
                        // 排除全0的空值
                        continue;
                    }

                    string macAddress = BitConverter.ToString(macBytes);
                    if (!string.IsNullOrEmpty(macAddress))
                    {
                        macs.Add(macAddress);
                    }
                }
                macs.Sort();
                htmlText.Value = CUtil.Join(macs, ",");
            }
            catch (Exception ex)
            {
                htmlText.Value = $"获取Mac异常：{ex.Message}";
            }
        })).SetColspan(3);


        // 运行信息
        panel.CreateFormGroup("运行信息");

        panel.CreateFormTitle("服务器运行时长");
        panel.CreateFormContent(new HtmlText(Formatter.TimeSpanLocal(new TimeSpan(Kernel.GetSystemTicks()), TimeUnit.Hour, 2)));

        panel.CreateFormTitle("网络名");
        panel.CreateFormContent(new HtmlText(Environment.UserDomainName));

        panel.CreateFormTitle("用户名");
        panel.CreateFormContent(new HtmlText(Environment.UserName));

        panel.CreateFormTitle("进程");
        panel.CreateFormContent(new HtmlText($"{Environment.ProcessId} - {Environment.ProcessPath}"));

        panel.CreateFormTitle("运行位数");
        panel.CreateFormContent(new HtmlText(Environment.Is64BitProcess ? "64位" : "32位"));

        panel.CreateFormTitle("内存占用");
        panel.CreateFormContent(new HtmlText(Formatter.MemorySize(Environment.WorkingSet)));

        panel.CreateFormTitle("执行目录");
        panel.CreateFormContent(new HtmlText(Util.GetConfigDirectory()));

        panel.CreateFormTitle("当前用户");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = Principal.Current.Inspect();
        })).SetColspan(3);

        panel.CreateFormTitle("当前UserAgent");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = control.Request.Headers.UserAgent.ToString();
        })).SetColspan(3);

        panel.CreateFormTitle("当前请求IP");
        panel.CreateFormContent(new HtmlText().AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            control.As<HtmlText>().Value = control.Request.Client.Ip.ToString();
        }));

        panel.CreateFormTitle("当前请求路径");
        panel.CreateFormContent(new HtmlText(Request.Path));

        panel.CreateFormTitle("当前请求基路径");
        panel.CreateFormContent(new HtmlText(Request.PathBase));

        panel.CreateFormTitle("当前请求参数");
        panel.CreateFormContent(new HtmlText(Request.QueryString));

        panel.CreateFormTitle("当前请求完全路径");
        panel.CreateFormContent(new HtmlText(Request.GetPathAndQueryString()));

        panel.CreateFormTitle("当前请求重写路径");
        panel.CreateFormContent(new HtmlText(Request.UnrewritedUrl));


        // 平台基本信息
        panel.CreateFormGroup("平台基本信息");

        panel.CreateFormTitle(GetPropertyString<Kernel>(nameof(Kernel.Status)));
        panel.CreateFormContent(new HtmlText(GetString(Kernel.Status)));

        statusMoreCells[0] = panel.CreateFormTitle();
        statusMoreCells[1] = panel.CreateFormContent(new StatusMore());

        panel.CreateFormTitle(GetPropertyString<Kernel>(nameof(Kernel.Version)));
        panel.CreateFormContent(new HtmlText(Kernel.Version.ToString() + (Kernel.IsDebugBuild ? " (debug)" : String.Empty)));

        panel.CreateFormTitle("运行目录");
        panel.CreateFormContent(new HtmlText(Path.GetRelativePath(Util.GetConfigDirectory(), Kernel.Properties.ConfigurationSection.GetRunDirectoryFullPath())));

        panel.CreateFormTitleTop("插件目录");
        HtmlDiv addinDictionaries;
        panel.CreateFormContent(addinDictionaries = new HtmlDiv());
        addinDictionaries.AddDataBinding(delegate (DataContext dataContext, Control control)
        {
            StringBuilder builder = new StringBuilder();
            foreach (AddinSourceProperty source in Kernel.Properties.ConfigurationSection.AddinSources)
            {
                builder.AppendFormat("<div>{0}</div>", Path.GetRelativePath(Util.GetConfigDirectory(), source.Directory)).AppendLine();
            }
            control.As<HtmlDiv>().SetHtmlContent(builder.ToString());
        });

        // 平台配置信息
        panel.CreateFormGroup("平台配置信息");

        panel.CreateFormTitle(GetPropertyString<EaConfigurationSection>(nameof(Kernel.Properties.ConfigurationSection.Beta)));
        panel.CreateFormContent(new HtmlText(Kernel.Properties.ConfigurationSection.Beta));

        panel.CreateFormTitle(GetPropertyString<EaConfigurationSection>(nameof(Kernel.Properties.ConfigurationSection.Debug)));
        panel.CreateFormContent(new HtmlText(Kernel.Properties.ConfigurationSection.Debug));

        panel.CreateFormTitle(GetPropertyString<EaConfigurationSection>(nameof(Kernel.Properties.ConfigurationSection.Designable)));
        panel.CreateFormContent(new HtmlText(Kernel.Properties.ConfigurationSection.Designable));

        panel.CreateFormTitle(GetPropertyString<EaConfigurationSection>(nameof(Kernel.Properties.ConfigurationSection.SkipMetaError)));
        panel.CreateFormContent(new HtmlText(Kernel.SkipMetaError));

        panel.CreateFormTitle(GetPropertyString<EaConfigurationSection>(nameof(Kernel.Properties.ConfigurationSection.Error)));
        panel.CreateFormContent(new HtmlText(Kernel.Properties.ConfigurationSection.Error));

        // 平台运行信息
        panel.CreateFormGroup("平台运行信息");

        panel.CreateFormTitle("运行内核版本");
        panel.CreateFormContent(new HtmlText(Kernel.IsDebugBuild ? "调试版" : "正式版"));

        panel.CreateFormTitle("已加载插件");
        panel.CreateFormContent(new HtmlText(Kernel.Addin.Addins.Count));

        panel.CreateFormTitle("内核启动耗时");
        panel.CreateFormContent(new HtmlText(Formatter.TimeSpanLocal(Kernel.TimeConsuming, TimeUnit.Millisecond, 2)));

        panel.CreateFormTitle("内核初始化于");
        panel.CreateFormContent(new HtmlText(Kernel.Properties.DateTime));

        panel.CreateFormTitle("内核启动于");
        panel.CreateFormContent(new HtmlText(Kernel.StartingTime.DateTime));

        panel.CreateFormTitle("内核运行时长");
        panel.CreateFormContent(new HtmlText(Formatter.TimeSpanLocal(DateTimeOffset.Now - Kernel.StartingTime)));

        panel.CreateFormTitle("内核准备次数");
        panel.CreateFormContent(new HtmlText(Kernel.PreparingCount));

        panel.CreateFormTitle(GetString(UsualText.ProcessStartTime));
        panel.CreateFormContent(new HtmlText(Process.GetCurrentProcess().StartTime));

        // 底部操作栏
        ButtonsBar operationPanel = ButtonsBar.CreateBottom();

        operationPanel.Right.Add(new KernelReleaseButton(false));
        operationPanel.Right.Add(new KernelReleaseButton(true));
        body.Controls.Add(operationPanel);
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class MetaStorageView : Control
    {
        private readonly MetaStoreType metaStoreType;
        private readonly HtmlDiv countView;
        private readonly HtmlDiv versionView;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaStoreType"></param>
        public MetaStorageView(MetaStoreType metaStoreType)
        {
            this.metaStoreType = metaStoreType;
            Controls.Add(countView = new HtmlDiv(), versionView = new HtmlDiv());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Kernel.Status == KernelStatus.Fatal)
            {
                countView.SetContent(GetString(UsualText.Error)).AddCss(ColorCssName.TextDanger);
                versionView.Visible = false;
                return;
            }

            IMetaStorage metaStorage = MetaUtil.GetStorage(Kernel, metaStoreType);
            int total = metaStorage.GetTotal(RunningContext);
            if (total == 0)
            {
                countView.SetContent(GetString(UsualText.EmptyBrackets));
                versionView.Visible = false;
            }
            else
            {
                countView.SetContent(total.ToString());
                versionView.SetContent(MetaUtil.BuildFriendlyVersion(metaStorage.GetMaxVersion(RunningContext)));
            }
        }
    }

    #region 状态详情

    /// <summary>
    /// 状态详情
    /// </summary>
    private sealed class StatusMore : Control, INamingContainer
    {
        readonly HtmlDiv errorType;
        readonly HtmlP errorBrief;
        readonly HtmlPre errorDetail;

        /// <summary>
        /// 
        /// </summary>
        public StatusMore()
        {
            Controls.Add(errorType = new HtmlDiv());
            Controls.Add(errorBrief = new HtmlP());
            Controls.Add(errorDetail = new HtmlPre());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            errorType.SetContent(GetString(Kernel.ErrorType));
            errorBrief.SetContent(Kernel.ErrorBrief);
            errorDetail.SetContent(Kernel.ErrorDetail);
        }
    }

    #endregion

    #region 重启内核

    /// <summary>
    /// 
    /// </summary>
    private sealed class KernelReleaseButton : HtmlButton
    {
        private readonly bool newEra;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newEra"></param>
        public KernelReleaseButton(bool newEra)
        {
            this.newEra = newEra;
            Content = newEra ? "重启内核并初始化" : "重启内核";
            CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
            FollowupAction = ButtonFollowupAction.Reload;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            base.OnPostBackEventRaised(eventArgument);
            Kernel.Release(newEra);
        }
    }

    #endregion
}

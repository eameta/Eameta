using Ea.Authorization;
using Ea.Extensive;
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("e9e79b03-e9c5-4d9e-897c-b4f1888e3908")] //039be7e9c5e99e4d897cb4f1888e3908
public sealed class DesktopKernel: AbstractPageControl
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
        OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm();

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

        panel.CreateFormGroup("配置信息");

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

        panel.CreateFormGroup("运行信息");

        panel.CreateFormTitle("运行内核版本");
        panel.CreateFormContent(new HtmlText(Kernel.IsDebugBuild ? "调试版" : "正式版"));

        panel.CreateFormTitle("已加载插件");
        panel.CreateFormContent(new HtmlText(Kernel.Addin.Addins.Count));

        panel.CreateFormTitle("内核启动耗时");
        panel.CreateFormContent(new HtmlText(Formatter.TimeSpanLocal(Kernel.TimeConsuming, TimeUnit.Millisecond, 2)));

        panel.CreateFormTitle("内核初始化于");
        panel.CreateFormContent(new HtmlText(Kernel.Properties.DateTime));

        panel.CreateFormTitle("内核启动于");
        panel.CreateFormContent(new HtmlText(Kernel.StartingTime));

        panel.CreateFormTitle("内核准备次数");
        panel.CreateFormContent(new HtmlText(Kernel.PreparingCount));

        panel.CreateFormTitle(GetString(UsualText.ProcessStartTime));
        panel.CreateFormContent(new HtmlText(Process.GetCurrentProcess().StartTime));

        panel.AppendTo<OneDimCellPanel>(body.Controls);

        ButtonsBar operationPanel = ButtonsBar.CreateBottom();

        operationPanel.Left.Add(new GcButtons());

        operationPanel.Right.Add(new KernelReleaseButton(false));
        operationPanel.Right.Add(new KernelReleaseButton(true));
        body.Controls.Add(operationPanel);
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

    #region GC

    /// <summary>
    /// 回收按钮组
    /// </summary>
    private sealed class GcButtons : AbstractHtmlElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public GcButtons() : base(HtmlTag.Div)
        {
            AddCss(DropdownCssName.Dropdown);

            new HtmlClientButton()
                .SetContent("内存回收")
                .SetDataToggle(UI.DataToggle.Dropdown)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, DropdownCssName.DropdownToggle)
                .AppendTo(Controls);

            HtmlUl ul = new HtmlUl()
                .AddCss(DropdownCssName.DropdownMenu)
                .AppendTo<HtmlUl>(Controls);

            AddBtn(ul, 0);
            AddBtn(ul, 1);
            AddBtn(ul, 2);
            new HtmlHr().AddCss(DropdownCssName.DropdownDivider)
                .AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
            AddBtn(ul, 2, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ul"></param>
        /// <param name="generation"></param>
        /// <param name="max"></param>
        private static void AddBtn(HtmlUl ul, int generation, bool max = false)
        {
            new GcButton(generation, max)
                .AddCss(DropdownCssName.DropdownItem)
                .AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class GcButton : HtmlButton
    {
        private readonly int generation;
        private readonly bool max;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="generation">第N代</param>
        /// <param name="max">极限回收</param>
        public GcButton(int generation, bool max = false)
        {
            this.generation = generation;
            this.max = max;
            if (max)
            {
                Content = "极限回收";
            }
            else
            {
                Content = $"第{generation}代";
            }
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
            if (max)
            {
                GC.Collect(2, GCCollectionMode.Forced, true, true);
            }
            else
            {
                GC.Collect(generation);
            }
        }
    }

    #endregion
}

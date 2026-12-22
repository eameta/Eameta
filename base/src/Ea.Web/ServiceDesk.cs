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
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Service;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web;

/// <summary>
/// 服务管理
/// </summary>
[PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
[GuidAttribute("edd67403-d540-409b-b7b0-ca9544006c7b")] //0374d6ed40d59b40b7b0ca9544006c7b
public sealed class ServiceDesk : AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);
        IList<ServiceInfo> serviceInfos = Kernel.Services.SortByRequires();

        int runCount = serviceInfos.Count(serviceInfo => serviceInfo.Status == ServiceStatus.Run);
        int noneCount = serviceInfos.Count(serviceInfo => serviceInfo.Status == ServiceStatus.None);
        int warnCount = serviceInfos.Count(serviceInfo => serviceInfo.Status == ServiceStatus.Warn);
        int errorCount = serviceInfos.Count(serviceInfo => serviceInfo.Status == ServiceStatus.Error);
        current.Set(nameof(PageSubtitle), $"{GetString(ServiceStatus.Run)} {runCount}，{GetString(ServiceStatus.None)} {noneCount}，{GetString(ServiceStatus.Warn)} {warnCount}，{GetString(ServiceStatus.Error)} {errorCount}");

        current.SetMulti(serviceInfos);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<ServiceInfo>().Add<string>(nameof(PageSubtitle));
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        PageSubtitle = DataContext.Get<string>(nameof(PageSubtitle));
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
        // 本页筛选
        TableClientFilterInput.CreateInline().AppendTo(head.Right);
        // 刷新按钮
        new HtmlButton().SetFollowupAction(ButtonFollowupAction.None).SetContent(GetString(UsualText.Refresh))
            .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary).AppendTo(head.Right);

        HtmlDiv body = new HtmlDiv()
            .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
            .SetIsShowClientId(true)
            .AppendTo<HtmlDiv>(Controls);

        Table grid = Table.CreateFirst();
        grid.Responsive = false;
        grid.FrozenLeftColCount = 2;
        body.Controls.Add(grid);

        // 
        grid.ColumnWith<Buttons>(GetString(UsualText.Action), null).AddAllCss(TextCssName.TextCenter);

        grid.ColumnWith<HtmlSpan>(GetString(UsualText.Service), delegate (HtmlSpan htmlSpan)
            {
                TableCell cell = (TableCell)htmlSpan.Parent;
                htmlSpan.AddDataBinding(delegate (DataContext dataContext, Control control)
                    {
                        ServiceInfo serviceInfo = dataContext.Get<ServiceInfo>();
                        HtmlSpan span = control.As<HtmlSpan>();
                        span.Content = serviceInfo.GetDisplayName(control.Kernel);
                        switch (serviceInfo.Status)
                        {
                            case ServiceStatus.None:
                                cell.AddCss(TableCssName.TableLight);
                                break;

                            case ServiceStatus.Run:
                                cell.AddCss(TableCssName.TableSuccess);
                                break;

                            case ServiceStatus.Warn:
                                cell.AddCss(TableCssName.TableWarning);
                                break;

                            case ServiceStatus.Error:
                                cell.AddCss(TableCssName.TableDanger);
                                break;


                        }
                    });
            });

        // 状态
        grid.ColumnWith<HtmlSpan>(GetString(UsualText.Status),
            delegate (HtmlSpan htmlSpan)
            {
                htmlSpan.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
                htmlSpan.AddDataBinding<ServiceInfo>(delegate (Control control, ServiceInfo serviceInfo)
                {
                    HtmlSpan span = control.As<HtmlSpan>();
                    span.SetContent(control.GetString(serviceInfo.Status) ?? serviceInfo.Status.ToString());
                    switch (serviceInfo.Status)
                    {
                        case ServiceStatus.None:
                            span.AddCss(BgCssName.BgSecondary);
                            break;

                        case ServiceStatus.Run:
                            span.AddCss(BgCssName.BgSuccess);
                            break;

                        case ServiceStatus.Warn:
                            span.AddCss(BgCssName.BgWarning);
                            span.AddAttribute(HtmlAttribute.Title, serviceInfo.ErrMsg);
                            break;

                        case ServiceStatus.Error:
                            span.AddCss(BgCssName.BgDanger);
                            span.AddAttribute(HtmlAttribute.Title, serviceInfo.ErrMsg);
                            break;
                    }
                });
            }).AddAllCss(TextCssName.TextCenter);

        grid.ColumnEval<ServiceInfo>(GetString(UsualText.Type), "Type.Name");

        grid.ColumnText<ServiceInfo>("启动时间", delegate (HtmlText htmlText, ServiceInfo serviceInfo)
            {
                if (serviceInfo.Instance != null)
                {
                    htmlText.Value = Formatter.DateTime(serviceInfo.Instance.StartAt);
                }
            }).AddAllCss(TextCssName.TextCenter);

        grid.ColumnText<ServiceInfo>("启动耗时", delegate (HtmlText htmlText, ServiceInfo serviceInfo)
            {
                if (serviceInfo.Instance != null)
                {
                    htmlText.Value = Formatter.TimeSpan(serviceInfo.Instance.StartingTimeConsuming, TimeUnit.Millisecond, 0);
                }
            }).AddAllCss(TextCssName.TextEnd);

        grid.ColumnEval<ServiceInfo>("调用次数", nameof(ServiceInfo.InvokeCount)).AddAllCss(TextCssName.TextEnd);

        grid.ColumnText<ServiceInfo>("依赖", delegate (HtmlText htmlText, ServiceInfo serviceInfo)
        {
            ICollection<Type> requires = serviceInfo.StaticRequires;
            htmlText.Value = CUtil.Join(CUtil.Convert<Type, string>(requires, delegate (Type require) { return GetString(require) ?? require.Name; }), Formatter.COMMA_SPACE);
        });
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class Buttons : AbstractHtmlElementControl
    {
        HtmlClientButton toggle;

        /// <summary>
        /// 
        /// </summary>
        public Buttons(): base(HtmlTag.Div)
        {
            AddCss(DropdownCssName.Dropdown);

            toggle = new HtmlClientButton()
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary, BtnCssName.BtnInline, DropdownCssName.DropdownToggle)
                .SetDataToggle(UI.DataToggle.Dropdown)
                .AppendTo<HtmlClientButton>(Controls);

            HtmlUl ul = new HtmlUl()
                .AddCss(DropdownCssName.DropdownMenu)
                .AppendTo<HtmlUl>(Controls);

            new StartOrStopButton(true).AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
            new StartOrStopButton(false).AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
            new StartOrStopButton(null).AppendTo(new HtmlLi().AppendTo(ul.Controls).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            toggle.SetContent(GetString(UsualText.Action));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class StartOrStopButton: HtmlButton
    {
        private readonly bool? isRunning;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isRunning"></param>
        public StartOrStopButton(bool? isRunning)
        {
            AddCss(DropdownCssName.DropdownItem);
            FollowupAction = ButtonFollowupAction.None;
            this.isRunning = isRunning;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ServiceInfo serviceInfo = DataContext.Get<ServiceInfo>();
            if (!isRunning.HasValue)
            {
                SetContent(GetString(UsualText.Restart));
                Argument = nameof(UsualText.Restart);
                AddCss(ColorCssName.TextPrimary);
            }
            else if (isRunning.Value)
            {
                SetContent(GetString(UsualText.Stop));
                Argument = nameof(UsualText.Stop);
                if (serviceInfo.Instance == null)
                {
                    AddAttribute(HtmlAttribute.Disabled, null);
                }
                else
                {
                    AddCss(ColorCssName.TextDanger);
                }
            }
            else
            {
                SetContent(GetString(UsualText.Start));
                Argument = nameof(UsualText.Start);
                if (serviceInfo.Instance != null)
                {
                    AddAttribute(HtmlAttribute.Disabled, null);
                }
                else
                {
                    AddCss(ColorCssName.TextSuccess);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            Type serviceType = DataContext.Get<ServiceInfo>().Type;
            switch (eventArgument)
            {
                case nameof(UsualText.Stop):
                    Kernel.Services.Release(RunningContext, serviceType);
                    break;

                case nameof(UsualText.Start):
                    Kernel.Services.EnsureGet(RunningContext, serviceType);
                    break;

                case nameof(UsualText.Restart):
                    Kernel.Services.Release(RunningContext, serviceType);
                    Kernel.Services.EnsureGet(RunningContext, serviceType);
                    break;
            }

            DirtyDataContext<ServiceInfo>();
        }
    }
}

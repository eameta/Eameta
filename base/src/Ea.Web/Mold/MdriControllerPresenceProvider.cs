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
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Design;
using Ea.Web.Nav;
using Ea.Web.Authentication;
using Ea.Web.Responsive;
using Ea.Web.Iconic;
using Ea.Web.Data.Inner;

namespace Ea.Web.Mold
{
    /// <summary>
    /// Multiple Document Region Interface，即分区域的MDI界面
    /// </summary>
    sealed class MdriControllerPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is MdriController ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();

            MdriController mdiController = root.As<MdriController>();

            ICollection<MenuTree> trees = runningContext.Service<IMenuService>().Trees;
            if (trees.Count > 0)
            {
                mdiController.MenuTreeId = CUtil.First(trees).Id;
            }

            // 上下布局容器
            HtmlDiv upAndDownContainer = ControlAnatomy.Create<HtmlDiv>(runningContext);
            upAndDownContainer.DesignTitle = "上下布局容器";
            mdiController.Controls.Add(upAndDownContainer);
            upAndDownContainer.AddCss(DisplayCssName.DFlex, FlexCssName.FlexColumn, SizingCssName.H100);

            // 上部分
            // 导航条
            HtmlHeader navbar = ControlAnatomy.Create<HtmlHeader>(runningContext);
            navbar.DesignTitle = "导航条";
            upAndDownContainer.Controls.Add(navbar);
            navbar.AddCss(NavbarCssName.Navbar, NavbarCssName.NavbarDark, NavbarCssName.NavbarMdiController)
                .AddStyle(HtmlStyle.BackgroundColor, "#346cb0")
                .AddStyle(HtmlStyle.Height, "3rem");
            // 品牌
            HtmlDiv brand = ControlAnatomy.Create<HtmlDiv>(runningContext);
            brand.DesignTitle = "品牌";
            navbar.Controls.Add(brand);
            brand.AddCss(NavbarCssName.NavbarBrand, DisplayCssName.DNone, DisplayCssName.DSmNone, DisplayCssName.DMdBlock, SpacingCssName.PS3)
                .AddStyle(HtmlStyle.Width, 15)
                .AddStyle(HtmlStyle.Height, "3rem")
                .AddStyle(HtmlStyle.Padding, "0.5rem 0 0 0")
                .AddStyle(HtmlStyle.BackgroundColor, "rgba(20,20,31,.06)");
            CreateLogo(runningContext, brand.Controls);

            // 区域切换
            new MdiRegionNav()
                .AddCss(NavCssName.Nav, MdiRegionNavCssName.Normal)
                .AppendTo(navbar.Controls);

            HtmlUl nav2 = new HtmlUl().AddCss(NavCssName.Nav, SpacingCssName.MSAuto, DisplayCssName.DNone, DisplayCssName.DSmNone, DisplayCssName.DMdFlex)
                .AppendTo<HtmlUl>(navbar.Controls);

            // 提醒按钮
            MdiHyperlink notificationHyperlink;
            new HtmlLi()
                .AddCss(NavCssName.NavItem)
                .Append((notificationHyperlink = new MdiHyperlink()).SetIcon(new SymbolIconKey("bell", "bootstrap-icons")).AddCss(NavCssName.NavLink, PositionCssName.PositionRelative))
                .AppendTo(nav2.Controls);
            new BentityScalarBadge().AddCss("badge-red").AppendTo(notificationHyperlink.Controls);

            // 待办按钮
            MdiHyperlink todoHyperlink;
            new HtmlLi()
                .AddCss(NavCssName.NavItem)
                .Append((todoHyperlink = new MdiHyperlink()).SetIcon(new SymbolIconKey("ui-checks-grid", "bootstrap-icons")).AddCss(NavCssName.NavLink, PositionCssName.PositionRelative))
                .AppendTo(nav2.Controls);
            new BentityScalarBadge().AddCss("badge-red").AppendTo(todoHyperlink.Controls);

            // 日程按钮
            new HtmlLi()
                .AddCss(NavCssName.NavItem)
                .Append(new MdiHyperlink().SetIcon(new SymbolIconKey("calendar-date", "bootstrap-icons")).AddCss(NavCssName.NavLink))
                .AppendTo(nav2.Controls);

            // 全屏按钮
            new HtmlLi()
                .AddCss(NavCssName.NavItem)
                .Append(new FullscreenButton()
                {
                    ExitIconKey = new SymbolIconKey("fullscreen-exit", "bootstrap-icons")
                }.SetIcon(new SymbolIconKey("fullscreen", "bootstrap-icons")).AddCss(FullscreenButtonCssName.Normal, NavCssName.NavLink))
                .AppendTo(nav2.Controls);

            // 当前人员信息以及注销
            CreateProfileAndLogout(runningContext, navbar.Controls);

            // 下部分
            // 区域容器
            MdiRegions regions = ControlAnatomy.Create<MdiRegions>(runningContext);
            regions.DesignTitle = "区域容器";
            upAndDownContainer.Controls.Add(regions);
            regions.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden, DisplayCssName.DFlex, MdiRegionsCssName.Normal);

            // 多区域
            // 重复控件
            Repeater repeater = new Repeater();
            regions.Controls.Add(repeater);
            RepeaterItem repeaterItem = new RepeaterItem();
            repeater.Controls.Add(repeaterItem);

            // 区域
            MdiRegion region = ControlAnatomy.Create<MdiRegion>(runningContext);
            region.DesignTitle = "区域";
            repeaterItem.Controls.Add(region);
            region.AddCss(DisplayCssName.DFlex, OverflowCssName.OverflowHidden, SizingCssName.H100, SizingCssName.Vw100);

            // 下左部分 - 主菜单区
            CreateMenuArea(runningContext, region.Controls);
            // 下右部分 - 主体工作区
            CreateMainArea(runningContext, region.Controls);
        }

        /// <summary>
        /// logo
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="container"></param>
        private void CreateLogo(IRunningContext runningContext, ControlCollection container)
        {
            Literal logo = ControlAnatomy.Create<Literal>(runningContext);
            logo.DesignTitle = "logo";
            logo.AppendTo(container);
            logo.Value = @"<div class=""d-flex text-white"">
    <svg style=""width:1.5em;height:1.5em;fill:currentColor;overflow:hidden;display:block;"" viewBox=""0 0 1024 1024"" version=""1.1"" xmlns=""http://www.w3.org/2000/svg"" p-id=""4852"">
        <path d=""M290.306439 218.184864c0-2.815969-1.087988-90.495005 20.671773-117.438708 22.015758-27.519697 85.055064-63.039307 85.055064-63.039307s71.935209-44.735508 85.183063-36.671597C494.656191 8.971165 492.352216 95.626212 492.352216 95.626212s-0.639993 85.631058-14.52784 110.334786C464.000528 230.600727 392.00132 273.672253 392.00132 273.672253s-63.039307 41.151547-84.671069 40.319556C286.082485 313.223818 290.242439 221.192831 290.306439 218.184864zM334.145956 656.388043c0.511994 15.551829 77.055152 56.127383 77.055152 56.127383s75.263172 41.343545 103.358863 41.343545c28.351688 0 101.054888-41.599542 101.054888-41.599542s66.815265-34.815617 76.735156-54.015406c9.727893-18.943792-72.639201-60.415335-75.263172-61.887319C614.654871 594.948719 538.687706 551.173201 504.640081 556.805139 469.760465 562.693074 407.937145 600.132662 407.937145 600.132662S333.633962 640.900214 334.145956 656.388043zM302.722302 590.980763c21.631762 0.831991 84.607069-40.319556 84.607069-40.319556s71.935209-43.071526 85.823056-67.711255C487.040275 458.374222 487.744267 372.679164 487.744267 372.679164S489.856244 286.088117 476.608389 278.024205C463.296536 269.960294 391.361327 314.631803 391.361327 314.631803S328.450019 350.34341 306.306263 377.671109C284.610501 404.678812 285.63449 492.293848 285.63449 495.237816 285.506491 498.117784 281.474536 590.212771 302.722302 590.980763zM787.964964 353.415376c13.951847 24.639729 85.951055 67.711255 85.951055 67.711255s62.975307 41.215547 84.607069 40.319556c21.183767-0.831991 17.151811-92.798979 17.087812-95.742947 0-2.879968 1.215987-90.431005-20.607773-117.566707-22.143756-27.391699-85.119064-63.039307-85.119064-63.039307s-71.935209-44.735508-85.183063-36.607597c-13.375853 7.999912-11.199877 94.590959-11.199877 94.590959S774.269115 328.903646 787.964964 353.415376zM717.821736 377.671109c-22.207756-27.391699-85.119064-63.103306-85.119064-63.103306S560.767464 269.960294 547.45561 278.024205C534.207756 286.088117 536.255733 372.679164 536.255733 372.679164s0.831991 85.631058 14.655839 110.270787c13.887847 24.639729 85.759057 67.711255 85.759057 67.711255s63.103306 41.151547 84.671069 40.319556c21.247766-0.831991 17.151811-92.926978 17.023813-95.806946C738.36551 492.293848 739.517497 404.678812 717.821736 377.671109zM546.303623 205.960998c13.759849 24.639729 85.759057 67.711255 85.759057 67.711255s63.039307 41.151547 84.671069 40.319556c21.183767-0.767992 17.151811-92.798979 17.087812-95.806946 0-2.815969 1.023989-90.495005-20.671773-117.438708-22.079757-27.519697-85.119064-63.039307-85.119064-63.039307S556.031516-7.092658 542.783661 0.971253C529.407809 8.971165 531.647784 95.626212 531.647784 95.626212S532.351776 181.25727 546.303623 205.960998zM231.299088 630.532328c13.823848-24.703728 14.591839-110.334786 14.591839-110.334786s2.175976-86.591047-11.071878-94.718958C221.379197 417.478671 149.443988 462.15018 149.443988 462.15018S86.596679 497.733789 64.452923 525.189487c-21.759761 27.071702-20.735772 114.622739-20.735772 117.502707C43.653152 645.636162 39.685195 737.667149 60.804963 738.56314c21.695761 0.703992 84.671069-40.383556 84.671069-40.383556S217.47524 654.980059 231.299088 630.532328zM860.924162 727.939256c-2.431973-1.343985-78.335138-45.247502-112.510762-39.423566-34.751618 5.695937-96.638937 43.263524-96.638937 43.263524s-74.303183 40.703552-73.855188 56.255381c0.639993 15.48783 77.119152 56.127383 77.119152 56.127383s75.263172 41.343545 103.294864 41.343545c28.351688 0 101.118888-41.727541 101.118888-41.727541s66.815265-34.815617 76.671157-54.015406C945.979226 770.882784 863.676132 729.283242 860.924162 727.939256zM65.476912 461.446188c21.631762 0.831991 84.671069-40.319556 84.671069-40.319556S222.083189 378.119104 235.971036 353.415376c13.823848-24.57573 14.655839-110.398786 14.655839-110.398786S252.738852 156.553542 239.554997 148.48963C226.115145 140.425719 154.179936 185.161227 154.179936 185.161227S91.204629 220.744836 69.124872 248.136534C47.365111 275.272236 48.453099 362.823273 48.453099 365.703241 48.3251 368.647209 44.293145 460.678196 65.476912 461.446188zM980.282849 642.692194c0.063999-2.879968 1.087988-90.431005-20.671773-117.502707-22.079757-27.455698-85.119064-63.039307-85.119064-63.039307s-71.80721-44.671509-85.183063-36.671597c-13.247854 8.127911-11.199877 94.718958-11.199877 94.718958s0.831991 85.631058 14.655839 110.334786c13.823848 24.51173 85.759057 67.711255 85.759057 67.711255s63.039307 41.087548 84.735068 40.383556C984.506802 737.667149 980.346848 645.636162 980.282849 642.692194zM445.312734 796.6745c9.663894-18.879792-72.639201-60.351336-75.327171-61.82332-2.431973-1.343985-78.335138-45.183503-112.510762-39.487566-34.687618 5.823936-96.638937 43.263524-96.638937 43.263524s-74.239183 40.831551-73.727189 56.38338 77.055152 56.063383 77.055152 56.063383 75.135174 41.343545 103.422862 41.343545 101.054888-41.599542 101.054888-41.599542S435.328843 815.938288 445.312734 796.6745zM613.886879 866.433733c-2.431973-1.343985-78.271139-45.183503-112.446763-39.423566-34.815617 5.823936-96.766936 43.199525-96.766936 43.199525s-74.175184 40.89555-73.66319 56.447379c0.511994 15.551829 77.055152 56.063383 77.055152 56.063383S483.136318 1024 511.360007 1024s101.054888-41.599542 101.054888-41.599542 66.815265-34.815617 76.671157-54.015406C698.813945 909.44126 616.51085 867.841717 613.886879 866.433733z"" p-id=""4853""></path>
    </svg>
    <div class=""d-inline-block ps-2 pt-1"">
        <h1 style=""font-size:1.05rem;line-height:1;margin-bottom:0"">易元中间件</h1>
        <div style=""font-size:0.75rem;line-height:1;text-align:center;"">eameta.com</div>
    </div>
</div>";
        }

        /// <summary>
        /// 人员信息及注销按钮
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="container"></param>
        private void CreateProfileAndLogout(IRunningContext runningContext, ControlCollection container)
        {
            HtmlDiv dropdown = new HtmlDiv()
                .AddCss(DropdownCssName.Dropdown, SpacingCssName.MS3)
                .AddStyle("border-left", "1px solid rgba(34,34,48,.12)")
                .SetDesignTitle("人员信息区")
                .AppendTo<HtmlDiv>(container);

            HtmlClientButton button = new HtmlClientButton()
                .AddCss(AccountCssName.BtnAccount, ColorCssName.TextWhite)
                .SetDataToggle(DataToggle.Dropdown)
                .AddStyle(HtmlStyle.Height, "3rem")
                .AppendTo<HtmlClientButton>(dropdown.Controls);

            new HtmlSpan()
                .AddCss(AvatarCssName.Avatar, AvatarCssName.AvatarMd)
                .SetDesignTitle("头像")
                .Append(new HtmlImg() { NullImageType = NullImageType.Nobody})
                .AppendTo(button.Controls);

            new HtmlSpan()
                .AddCss(AccountCssName.AccountSummary)
                .Append(new HtmlSpan().AddCss(AccountCssName.AccountName)
                    .Append(new HtmlText("<%@Sys:CurrentUserName%>") { Evaluable = true })
                    .SetDesignTitle("人员名称"))
                .Append(new HtmlSpan().SetContent("人员的描述信息等").AddCss(AccountCssName.AccountDescription).SetDesignTitle("人员详情"))
                .SetDesignTitle("人员概要")
                .AppendTo(button.Controls);

            HtmlDiv dropdownMenu = new HtmlDiv()
                .AddCss(DropdownCssName.DropdownMenu, DropdownCssName.DropdownMenuEnd)
                .SetDesignTitle("弹出菜单")
                .AppendTo<HtmlDiv>(dropdown.Controls);

            // 注销按钮
            LogoutHyperlink logoutHyperlink = new LogoutHyperlink();
            logoutHyperlink.FollowupAction = LogoutFollowupAction.Jump;
            logoutHyperlink.ResponderKey = Responder.Get<Default>(runningContext).Key;
            logoutHyperlink.SetHtmlContent(" 注销")
                .SetIcon(Icons.SignOut)
                .AddCss(DropdownCssName.DropdownItem);
            logoutHyperlink.AppendTo(dropdownMenu.Controls);
        }

        #region 主菜单区

        /// <summary>
        /// 创建主菜单区
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="container"></param>
        private void CreateMenuArea(IRunningContext runningContext, ControlCollection container)
        {
            HtmlDiv menuArea = ControlAnatomy.Create<HtmlDiv>(runningContext);
            container.Add(menuArea);
            menuArea.AddStyle("min-width", 15)
                .AddCss(DisplayCssName.DMdFlex, FlexCssName.FlexColumn, SpacingCssName.PT3, MdiCssName.LeftMenu);
            menuArea.DesignTitle = "左菜单区";

            // 菜单
            UlTreeMenu menu = ControlAnatomy.Create<UlTreeMenu>(runningContext);
            menu.AddCss(TypographyCssName.ListUnstyled, UlTreeMenuCssName.Normal);
            ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowAuto)
                .Append(menu)
                .AppendTo(menuArea.Controls);
        }

        #endregion

        #region 主体区

        /// <summary>
        /// 创建主体区
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="container"></param>
        private void CreateMainArea(IRunningContext runningContext, ControlCollection container)
        {
            // 主区域容器
            HtmlDiv mainArea = ControlAnatomy.Create<HtmlDiv>(runningContext);
            container.Add(mainArea);
            mainArea.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden);
            mainArea.DesignTitle = "主体区";

            // 垂直布局
            HtmlDiv verticalFlexContainer = ControlAnatomy.Create<HtmlDiv>(runningContext);
            mainArea.Controls.Add(verticalFlexContainer);
            verticalFlexContainer.AddCss(DisplayCssName.DFlex, FlexCssName.FlexColumn, SizingCssName.H100);
            verticalFlexContainer.DesignTitle = "垂直伸缩布局容器";

            // 顶部垫片
            HtmlDiv top = ControlAnatomy.Create<HtmlDiv>(runningContext);
            verticalFlexContainer.Controls.Add(top);
            top.AddStyle(HtmlStyle.Height, "0.2rem")
                .AddStyle("min-height", "0.2rem")
                .AddStyle(HtmlStyle.BackgroundColor, "var(--bs-gray-200)");
            top.DesignTitle = "主顶部";

            // 标签
            MdiTabs tabs = ControlAnatomy.Create<MdiTabs>(runningContext);
            tabs.AddCss(MdiTabsCssName.Normal);
            ControlAnatomy.Create<HtmlDiv>(runningContext)
                .AddStyle(HtmlStyle.BackgroundColor, "var(--bs-gray-200)")
                .Append(tabs)
                .AppendTo(verticalFlexContainer.Controls);

            // Iframes
            ControlAnatomy.Create<MdiIframes>(runningContext)
                .AddCss(FlexCssName.FlexGrow1, SizingCssName.W100, OverflowCssName.OverflowHidden)
                .AppendTo(verticalFlexContainer.Controls);
        }

        #endregion
    }
}

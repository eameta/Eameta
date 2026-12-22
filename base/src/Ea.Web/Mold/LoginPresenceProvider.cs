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
using Ea.Design;
using Ea.Web;
using Ea.Web.Authentication;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 登录布局提供器
    /// </summary>
    sealed class LoginPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is Default || root is DefaultMobile
                ? MatchLevel.BestMatch
                : root is Any
                    ? MatchLevel.Match
                    : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            // 继承老控件的已有属性
            LoginBox old = root.FindControl<LoginBox>();

            root.Controls.Clear();

            // 内嵌基本样式
            InbuiltCss inbuiltCss = new InbuiltCss(@"
html,body{height:100%}
main{height:100%;}

.auth-form {
    position: relative;
    padding: 2rem 1.25rem 0;
    width: 100%;
    z-index: 1;
}
@media (min-width:768px) {
	.auth-form {
		padding: 2rem;
		max-width: 420px;
		border-radius: .25rem;
		background-color: #fff;
		box-shadow: 0 0.5rem 1rem rgb(0 0 0 / 15%);
	}
}
");
            inbuiltCss.SetDesignTitle("基本样式");
            root.Controls.Add(inbuiltCss);

            // 背景样式
            InbuiltCss inbuiltBgCss = new InbuiltCss(@"
/* ===== 主题变量：浅色 ===== */
:root,
[data-bs-theme=""light""] {
  --page-bg: #f0f4ff;
  --glow-1: rgba(56, 189, 248, .30);
  --glow-2: rgba(139, 92, 246, .26);
  --glow-3: rgba(52, 211, 153, .28);
  --form-card-bg: rgba(255, 255, 255, .72);
  --form-card-border: rgba(255, 255, 255, .60);
  --form-card-shadow: 0 .5rem 1.5rem rgba(15, 23, 42, .08);
}

/* ===== 主题变量：深色 ===== */
[data-bs-theme=""dark""] {
  --page-bg: #0b1026;
  --glow-1: rgba(56, 189, 248, .42);
  --glow-2: rgba(139, 92, 246, .42);
  --glow-3: rgba(34, 197, 94, .32);
  --form-card-bg: rgba(15, 23, 42, .65);
  --form-card-border: rgba(255, 255, 255, .08);
  --form-card-shadow: 0 .5rem 1.5rem rgba(0, 0, 0, .50);
}

main {
  background-color: var(--page-bg);
  background-image:
    radial-gradient(ellipse 60% 40% at 20% 20%, var(--glow-1), transparent 70%),
    radial-gradient(ellipse 70% 40% at 80% 30%, var(--glow-2), transparent 70%),
    radial-gradient(ellipse 60% 50% at 50% 85%, var(--glow-3), transparent 70%);
  background-repeat: no-repeat;
  background-size: 200% 200%;
  background-position: 0% 0%, 100% 0%, 50% 100%;
  animation: aurora 8s ease-in-out infinite alternate;
  transition: background-color .35s ease;
}

@keyframes aurora {
  to { background-position: 60% 40%, 30% 70%, 80% 20%; }
}
");
            inbuiltBgCss.SetDesignTitle("背景样式");
            root.Controls.Add(inbuiltBgCss);

            // 整高整宽，垂直水平居中
            HtmlDiv main = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(DisplayCssName.DFlex, SizingCssName.H100, SizingCssName.W100, FlexCssName.JustifyContentCenter, FlexCssName.AlignItemsCenter)
                .SetDesignTitle("整高整宽且居中").AppendTo<HtmlDiv>(root.Controls);

            // 登录区
            HtmlDiv authForm = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss("auth-form")
                .SetDesignTitle("登录区")
                .AppendTo<HtmlDiv>(main.Controls);

            string logo = @"<svg style=""width:1.3em;height:1.3em;fill:currentColor;overflow:hidden;"" class=""text-primary me-2"" viewBox=""0 0 1024 1024"" version=""1.1"" xmlns=""http://www.w3.org/2000/svg""><path d=""M290.306439 218.184864c0-2.815969-1.087988-90.495005 20.671773-117.438708 22.015758-27.519697 85.055064-63.039307 85.055064-63.039307s71.935209-44.735508 85.183063-36.671597C494.656191 8.971165 492.352216 95.626212 492.352216 95.626212s-0.639993 85.631058-14.52784 110.334786C464.000528 230.600727 392.00132 273.672253 392.00132 273.672253s-63.039307 41.151547-84.671069 40.319556C286.082485 313.223818 290.242439 221.192831 290.306439 218.184864zM334.145956 656.388043c0.511994 15.551829 77.055152 56.127383 77.055152 56.127383s75.263172 41.343545 103.358863 41.343545c28.351688 0 101.054888-41.599542 101.054888-41.599542s66.815265-34.815617 76.735156-54.015406c9.727893-18.943792-72.639201-60.415335-75.263172-61.887319C614.654871 594.948719 538.687706 551.173201 504.640081 556.805139 469.760465 562.693074 407.937145 600.132662 407.937145 600.132662S333.633962 640.900214 334.145956 656.388043zM302.722302 590.980763c21.631762 0.831991 84.607069-40.319556 84.607069-40.319556s71.935209-43.071526 85.823056-67.711255C487.040275 458.374222 487.744267 372.679164 487.744267 372.679164S489.856244 286.088117 476.608389 278.024205C463.296536 269.960294 391.361327 314.631803 391.361327 314.631803S328.450019 350.34341 306.306263 377.671109C284.610501 404.678812 285.63449 492.293848 285.63449 495.237816 285.506491 498.117784 281.474536 590.212771 302.722302 590.980763zM787.964964 353.415376c13.951847 24.639729 85.951055 67.711255 85.951055 67.711255s62.975307 41.215547 84.607069 40.319556c21.183767-0.831991 17.151811-92.798979 17.087812-95.742947 0-2.879968 1.215987-90.431005-20.607773-117.566707-22.143756-27.391699-85.119064-63.039307-85.119064-63.039307s-71.935209-44.735508-85.183063-36.607597c-13.375853 7.999912-11.199877 94.590959-11.199877 94.590959S774.269115 328.903646 787.964964 353.415376zM717.821736 377.671109c-22.207756-27.391699-85.119064-63.103306-85.119064-63.103306S560.767464 269.960294 547.45561 278.024205C534.207756 286.088117 536.255733 372.679164 536.255733 372.679164s0.831991 85.631058 14.655839 110.270787c13.887847 24.639729 85.759057 67.711255 85.759057 67.711255s63.103306 41.151547 84.671069 40.319556c21.247766-0.831991 17.151811-92.926978 17.023813-95.806946C738.36551 492.293848 739.517497 404.678812 717.821736 377.671109zM546.303623 205.960998c13.759849 24.639729 85.759057 67.711255 85.759057 67.711255s63.039307 41.151547 84.671069 40.319556c21.183767-0.767992 17.151811-92.798979 17.087812-95.806946 0-2.815969 1.023989-90.495005-20.671773-117.438708-22.079757-27.519697-85.119064-63.039307-85.119064-63.039307S556.031516-7.092658 542.783661 0.971253C529.407809 8.971165 531.647784 95.626212 531.647784 95.626212S532.351776 181.25727 546.303623 205.960998zM231.299088 630.532328c13.823848-24.703728 14.591839-110.334786 14.591839-110.334786s2.175976-86.591047-11.071878-94.718958C221.379197 417.478671 149.443988 462.15018 149.443988 462.15018S86.596679 497.733789 64.452923 525.189487c-21.759761 27.071702-20.735772 114.622739-20.735772 117.502707C43.653152 645.636162 39.685195 737.667149 60.804963 738.56314c21.695761 0.703992 84.671069-40.383556 84.671069-40.383556S217.47524 654.980059 231.299088 630.532328zM860.924162 727.939256c-2.431973-1.343985-78.335138-45.247502-112.510762-39.423566-34.751618 5.695937-96.638937 43.263524-96.638937 43.263524s-74.303183 40.703552-73.855188 56.255381c0.639993 15.48783 77.119152 56.127383 77.119152 56.127383s75.263172 41.343545 103.294864 41.343545c28.351688 0 101.118888-41.727541 101.118888-41.727541s66.815265-34.815617 76.671157-54.015406C945.979226 770.882784 863.676132 729.283242 860.924162 727.939256zM65.476912 461.446188c21.631762 0.831991 84.671069-40.319556 84.671069-40.319556S222.083189 378.119104 235.971036 353.415376c13.823848-24.57573 14.655839-110.398786 14.655839-110.398786S252.738852 156.553542 239.554997 148.48963C226.115145 140.425719 154.179936 185.161227 154.179936 185.161227S91.204629 220.744836 69.124872 248.136534C47.365111 275.272236 48.453099 362.823273 48.453099 365.703241 48.3251 368.647209 44.293145 460.678196 65.476912 461.446188zM980.282849 642.692194c0.063999-2.879968 1.087988-90.431005-20.671773-117.502707-22.079757-27.455698-85.119064-63.039307-85.119064-63.039307s-71.80721-44.671509-85.183063-36.671597c-13.247854 8.127911-11.199877 94.718958-11.199877 94.718958s0.831991 85.631058 14.655839 110.334786c13.823848 24.51173 85.759057 67.711255 85.759057 67.711255s63.039307 41.087548 84.735068 40.383556C984.506802 737.667149 980.346848 645.636162 980.282849 642.692194zM445.312734 796.6745c9.663894-18.879792-72.639201-60.351336-75.327171-61.82332-2.431973-1.343985-78.335138-45.183503-112.510762-39.487566-34.687618 5.823936-96.638937 43.263524-96.638937 43.263524s-74.239183 40.831551-73.727189 56.38338 77.055152 56.063383 77.055152 56.063383 75.135174 41.343545 103.422862 41.343545 101.054888-41.599542 101.054888-41.599542S435.328843 815.938288 445.312734 796.6745zM613.886879 866.433733c-2.431973-1.343985-78.271139-45.183503-112.446763-39.423566-34.815617 5.823936-96.766936 43.199525-96.766936 43.199525s-74.175184 40.89555-73.66319 56.447379c0.511994 15.551829 77.055152 56.063383 77.055152 56.063383S483.136318 1024 511.360007 1024s101.054888-41.599542 101.054888-41.599542 66.815265-34.815617 76.671157-54.015406C698.813945 909.44126 616.51085 867.841717 613.886879 866.433733z""></path></svg>";
            // logo
            ControlAnatomy.Create<HtmlDiv>(runningContext).SetHtmlContent(logo)
                .AddCss(TextCssName.FontSize2, TextCssName.TextCenter, SpacingCssName.MB4)
                .AppendTo(authForm.Controls);
            // 标题
            ControlAnatomy.Create<HtmlH3>(runningContext).SetHtmlContent("登录易元中间件系统")
                .AddCss(DisplayCssName.DFlex, FlexCssName.JustifyContentCenter, SpacingCssName.MB5)
                .AppendTo(authForm.Controls);

            LoginBox ajaxLoginBox = ControlAnatomy.Create<LoginBox>(runningContext)
                .AppendTo<LoginBox>(authForm.Controls);
            if (old != null)
            {
                ajaxLoginBox.SuccessResponderKey = old.SuccessResponderKey;
            }

            new LoginNameInput() { IsFocus = true }
                .SetPlaceHolder("登录名")
                .AppendTo(new HtmlDiv().AddCss(SpacingCssName.MB3).AppendTo(ajaxLoginBox.Controls).Controls);
            new LoginPasswordInput()
                .SetPlaceHolder("密码")
                .AppendTo(new HtmlDiv().AddCss(SpacingCssName.MB4).AppendTo(ajaxLoginBox.Controls).Controls);
            
            ControlAnatomy.Create<LoginSubmitButton>(runningContext)
                .SetContent("登录", HtmlContentPosition.End)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AddStyle("letter-spacing", "0.5rem")
                .Append(new LoginStatusPanel().AddCss(SpinnerCssName.SpinnerBorder, SpinnerCssName.SpinnerBorderSm, SpacingCssName.ME2))
                .AppendTo(new HtmlDiv().AddCss(SpacingCssName.MB3, DisplayCssName.DGrid).AppendTo(ajaxLoginBox.Controls).Controls);

            // 错误信息显示面板
            new LoginErrorPanel()
                .AddCss(AlertCssName.Alert, AlertCssName.AlertDanger, SpacingCssName.P1, SpacingCssName.PX3)
                .AppendTo(ajaxLoginBox.Controls);

            // 底部申明
            HtmlDiv copyrightPanel = new HtmlDiv().AddCss(TextCssName.TextCenter, SpacingCssName.MT4).AppendTo<HtmlDiv>(ajaxLoginBox.Controls);
            new HtmlSmall().SetContent("eameta.com").AddCss(ColorCssName.TextBodyTertiary).AppendTo(copyrightPanel.Controls);
        }
    }
}

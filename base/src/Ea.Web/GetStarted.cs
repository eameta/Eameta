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
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Deployment;

namespace Ea.Web
{
    /// <summary>
    /// 开始页面（应用为空时）
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("ebd67403-5459-4698-8267-3d03c8dfc060")] //0374d6eb5954984682673d03c8dfc060
    [PageTypeAttribute(PageType.Mdi, FormType.None)]
    public sealed class GetStarted: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls).AddCss(SpacingCssName.MT5).As<HtmlDiv>();
            HtmlDiv container = new HtmlDiv().AddCss(LayoutCssName.Container).AppendTo<HtmlDiv>(body.Controls);
            HtmlDiv row = new HtmlDiv().AddCss(LayoutCssName.Row).AppendTo<HtmlDiv>(container.Controls);

            // 导入应用包
            HtmlDiv importingContainer = new HtmlDiv().AddCss(LayoutCssName.Col6, TextCssName.TextCenter, BorderCssName.BorderEnd).AppendTo<HtmlDiv>(row.Controls);

            new HtmlH2().SetContent("导入应用包").AddCss(SpacingCssName.MB4).AppendTo(importingContainer.Controls);
            importingContainer.Controls.Add(Create<HtmlDiv>(new Literal(@"<svg style=""width:10em; height:10em;vertical-align: middle;fill: currentColor;overflow: hidden;"" viewBox=""0 0 1024 1024"" version=""1.1"" xmlns=""http://www.w3.org/2000/svg"" p-id=""22396"">
    <path d=""M417.798203 1016.25308c28.670112 16.894887 51.196629 5.631629 51.196629-28.670112V588.76123c0-34.301741-23.038483-68.603482-51.196629-85.49837L87.579948 297.964379c-28.670112-11.263258-51.196629 0-51.196629 28.670112v398.821738c0 34.301741 23.038483 68.603482 51.196629 85.49837l330.218255 205.298481zM138.776577 172.532639c-28.670112 16.894887-28.670112 39.93337 0 56.828258l325.098592 205.298481c28.670112 16.894887 68.603482 16.894887 96.761628 5.631629L885.73539 274.925896c28.670112-16.894887 28.670112-39.93337 0-56.828258L543.229944 12.799157c-23.038483-16.894887-68.603482-16.894887-96.761629 0L138.776577 172.532639z m421.86022 815.050329c0 34.301741 23.038483 45.565 51.196629 28.670112l325.098592-165.365111c28.670112-16.894887 51.196629-51.196629 51.196629-85.49837v-399.333704c0-34.301741-23.038483-45.565-51.196629-28.670112l-325.098592 165.365111c-28.670112 16.894887-51.196629 51.196629-51.196629 85.49837v399.333704z"" p-id=""22397""></path>
</svg>")).AddCss(SpacingCssName.MB4));

            CreateApplicationPackageEntry(importingContainer.Controls);

            // 其它功能
            HtmlDiv othersContainer = new HtmlDiv().AddCss(LayoutCssName.Col6, TextCssName.TextCenter).AppendTo<HtmlDiv>(row.Controls);

            new HtmlH2().SetContent("其它功能入口").AddCss(SpacingCssName.MB4).AppendTo(othersContainer.Controls);
            CreateControlDeskEntry(othersContainer.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private void CreateApplicationPackageEntry(ControlCollection container)
        {
            HtmlA.Create<ApplicationPackageImportUpload>(RunningContext, "导入应用包")
                .AddParameter(DeploymentConst.PARAM_FIRST, true)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLarge, BtnCssName.BtnSuccess)
                .AppendTo(container);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private void CreateControlDeskEntry(ControlCollection container)
        {
            HtmlA.Create<ControlDesktop>(RunningContext, "进入控制面板")
                .AppendTo(container);
        }
    }
}

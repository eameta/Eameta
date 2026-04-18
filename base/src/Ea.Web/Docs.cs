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

using Ea.Data;
using Ea.Web.Api;
using Ea.Web.Responsive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 响应者文档查询
    /// </summary>
    [GuidAttribute("78727603-12f9-49f7-9c1e-8ae2a001066c")] //03767278f912f7499c1e8ae2a001066c
    public sealed class Docs: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default);

            HtmlDiv body = CreateBody(Controls);
            body.AddStyle(HtmlStyle.MarginLeft, 22);

            CreateHeader(body.Controls, "表单", "数据存取的数据结构。");
            HtmlP entityP = new HtmlP();
            body.Controls.Add(entityP);
            //CreateHyperlink<BentityList>(entityP.Controls, "表单");

            // API
            CreateHeader(body.Controls, "API", "对外提供接口，通过这些接口来调用应用的功能。");
            HtmlP apiP = new HtmlP();
            body.Controls.Add(apiP);
            CreateHyperlink<ApiDocs>(apiP.Controls, GetString<ApiDocs>());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="heading"></param>
        /// <param name="subtitle"></param>
        private void CreateHeader(ControlCollection container, string heading, string subtitle)
        {
            container.Add(Create<HtmlH5>(new HtmlText(heading), Literal.Space(), Create<HtmlSmall>(new HtmlText(subtitle)).AddCss(ColorCssName.TextBodyTertiary)).AddCss(SpacingCssName.MT4));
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
    }
}

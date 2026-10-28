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
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 建设中
    /// </summary>
    [DesignIgnoreAttribute]
    [GuidAttribute("edd67403-96b4-436e-a162-4bca5c06fc57")] //0374d6edb4966e43a1624bca5c06fc57
    [PageTypeAttribute(PageType.Special, FormType.None)]
    public sealed class UnderConstruction : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            HtmlDiv container = new HtmlDiv();
            Controls.Add(container);
            container.AddStyle(HtmlStyle.TextAlign, HtmlStyleValue.CENTER).AddStyle(HtmlStyle.Color, "#999");

            container.Controls.Add(new Literal(@"<svg style=""width:25em; height:25em;vertical-align: middle;fill: currentColor;overflow: hidden;"" viewBox=""0 0 1024 1024"" version=""1.1"" xmlns=""http://www.w3.org/2000/svg"" p-id=""430"">
    <path d=""M695.7 176.3L892.1 303v22.6l-174.6-108v42.9l174.5 101v22.7l-174.5-96.5v42.8L892 419.9v22.7l-174.4-84.9v42.9L892 478.3V501l-174.4-73.2v42.9L892 536.8v22.7l-174.4-61.6v42.9l174.3 54.5V618l-174.3-50v42.9l174.3 42.9v22.7l-174.3-38.4v42.8L891.8 712v22.7l-174.3-26.8v42.8l174.2 19.7v22.7l-174.2-15.2v42.8l174.2 8.1v18.7H361.8v-14.7l319.9-12.7V777l-319.9 24.1v-20.2l319.9-31.3v-43.3L361.9 749v-20.2l319.8-49.9v-43.3l-319.8 61.2v-20.3l319.8-68.4v-43.2l-319.8 79.8v-20.2l319.8-87v-43.2L362 592.6v-20.2l319.7-105.5v-43.2L362 540.5v-20.3l319.7-124.1v-43.2L362 488.3v-20.2l319.7-142.6v-43.2L362 436.3v-20.2l319.6-161.2v-43.2L362.1 384v-20.2l333.6-187.5zM183.9 847.7V474.2l40-20.8v394.3h125.9l1.1-431.4-101.4-47.7-106.9 66.6v412.5zM64.4 815.3h895.1v32.3H64.4z"" p-id=""431""></path>
</svg>"));
            new HtmlH1().SetContent("正在建设中...").AddStyle(HtmlStyle.FontSize, "2.5rem").AppendTo(container.Controls);
        }
    }
}

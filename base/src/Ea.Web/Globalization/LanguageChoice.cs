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

using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Ea.Web.Globalization
{
    /// <summary>
    /// 语言切换
    /// </summary>
    [ControlTag(ControlTag.Nav)]
    [HtmlTag(HtmlTag.Select)]
    [XmlSerializable]
    [GuidAttribute("cab66c03-0f24-4a2d-9978-b67eaca2199b")] //036cb6ca240f2d4a9978b67eaca2199b
    public sealed class LanguageChoice: AbstractHtmlSelect<string>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (IsPostBack)
            {
                string cultureName;
                if (TryGetPostBackValue(out cultureName))
                {
                    RequestCulture.SetCookie(Page.HttpContext, CultureInfo.GetCultureInfo(cultureName));
                }
            }

            foreach(CultureInfo cultureInfo in Kernel.Properties.Loading.Culture.UiCultureInfos)
            {
                AddOption(cultureInfo.NativeName, cultureInfo.Name);
            }
            InitialValue = Thread.CurrentThread.CurrentUICulture.Name;
            IsPostBackOnChanged = true;
        }
    }
}

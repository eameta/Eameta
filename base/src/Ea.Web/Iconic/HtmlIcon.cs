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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography)]
    [HtmlTag(HtmlTag.I)]
    [GuidAttribute("05606d03-2850-451a-b258-e283c03ca425")] //036d600550281a45b258e283c03ca425
    public sealed class HtmlIcon: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlIcon() : base(HtmlTag.I)
        {
            AddCss(IconCssName.Icon);
        }

        /// <summary>
        /// 
        /// </summary>
        public IconKey IconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            Icon icon;
            if (IconKey != null && Service<IIconService>().TryGet(IconKey, out icon))
            {
                writer.Write(icon.GetHtml());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(IconCssName.Icon);
        }
    }
}

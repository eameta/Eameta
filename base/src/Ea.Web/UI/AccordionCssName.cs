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
using System.Runtime.InteropServices;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 手风琴
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("24fd70be-31f2-50db-ad16-b859a9889bf3")] //be70fd24f231db50ad16b859a9889bf3
    public enum AccordionCssName
    {
        /// <summary>
        /// 手风琴
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion")]
        Accordion,
        /// <summary>
        /// 手风琴主体
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-body")]
        AccordionBody,
        /// <summary>
        /// 手风琴按钮
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-button")]
        AccordionButton,
        /// <summary>
        /// 手风琴折叠区
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-collapse")]
        AccordionCollapse,
        /// <summary>
        /// 无边框手风琴
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-flush")]
        AccordionFlush,
        /// <summary>
        /// 手风琴头部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-header")]
        AccordionHeader,
        /// <summary>
        /// 手风琴项
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "accordion-item")]
        AccordionItem
    }
}

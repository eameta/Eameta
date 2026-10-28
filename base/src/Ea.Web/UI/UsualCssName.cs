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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("c2d77403-b579-4918-a6ca-0f3f90ffe86c")] //0374d7c279b51849a6ca0f3f90ffe86c
    public enum UsualCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "active")]
        Active,
        /// <summary>
        /// 清除浮动（放在父容器）
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "clearfix")]
        Clearfix,
        /// <summary>
        /// 关闭按钮
        /// </summary>
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "close")]
        Close,
        /// <summary>
        /// 禁用
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "disabled")]
        Disabled,
        /// <summary>
        /// 隐藏控件文本（可采用图标取代文本显示，既美观又不影响SEO）
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "text-hide")]
        TextHide,
        /// <summary>
        /// 垂直分隔线
        /// </summary>
        [EnumCssTarget(typeof(HtmlDiv))]
        [EnumCssName(EnumCssType.Inbuilt, "vr")]
        Vr
    }
}

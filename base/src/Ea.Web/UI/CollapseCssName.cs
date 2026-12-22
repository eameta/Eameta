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
    /// 折叠
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("d9d57403-cfaa-4051-b7dd-bfa97ea34e99")] //0374d5d9aacf5140b7ddbfa97ea34e99
    public enum CollapseCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "collapse")]
        Collapse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "collapse-horizontal")]
        CollapseHorizontal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "show")]
        Show,
        /// <summary>
        /// 已折叠
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "collapsed")]
        Collapsed
    }
}

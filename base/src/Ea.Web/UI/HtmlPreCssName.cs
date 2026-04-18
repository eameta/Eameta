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
    [EnumCssTarget(HtmlTag.Pre)]
    [EnumCssGroup]
    [GuidAttribute("b2d77403-67b5-4093-b813-cf468781f26d")] //0374d7b2b5679340b813cf468781f26d
    public enum HtmlPreCssName
    {
        /// <summary>
        /// 可滚动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pre-scrollable")]
        Scrollable,
        /// <summary>
        /// 朴素格式
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pre-wrapable")]
        Wrapable
    }
}

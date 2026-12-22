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
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("bcd77403-d75d-45c8-8199-c1941fc08b45")] //0374d7bc5dd7c8458199c1941fc08b45
    public enum PositionCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "position-static")]
        PositionStatic,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "position-relative")]
        PositionRelative,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "position-absolute")]
        PositionAbsolute,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "position-fixed")]
        PositionFixed,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "position-sticky")]
        PositionSticky,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "top-0")]
        Top0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "top-50")]
        Top50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "top-100")]
        Top100,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "start-0")]
        Start0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "start-50")]
        Start50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "start-100")]
        Start100,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bottom-0")]
        Bottom0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bottom-50")]
        Bottom50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bottom-100")]
        Bottom100,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "end-0")]
        End0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "end-50")]
        End50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "end-100")]
        End100,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "translate-middle")]
        TranslateMiddle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "translate-middle-x")]
        TranslateMiddleX,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "translate-middle-y")]
        TranslateMiddleY,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fixed-top")]
        FixedTop,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fixed-bottom")]
        FixedBottom,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-top")]
        StickyTop,
        /// <summary>
        /// 粘性 底部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-bottom")]
        StickyBottom,
        /// <summary>
        /// 粘性 底部（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-lg-bottom")]
        StickyLgBottom,
        /// <summary>
        /// 粘性 顶部（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-lg-top")]
        StickyLgTop,
        /// <summary>
        /// 粘性 底部（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-md-bottom")]
        StickyMdBottom,
        /// <summary>
        /// 粘性 顶部（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-md-top")]
        StickyMdTop,
        /// <summary>
        /// 粘性 底部（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-sm-bottom")]
        StickySmBottom,
        /// <summary>
        /// 粘性 顶部（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-sm-top")]
        StickySmTop,
        /// <summary>
        /// 粘性 底部（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-xl-bottom")]
        StickyXlBottom,
        /// <summary>
        /// 粘性 顶部（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-xl-top")]
        StickyXlTop,
        /// <summary>
        /// 粘性 底部（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-xxl-bottom")]
        StickyXxlBottom,
        /// <summary>
        /// 粘性 顶部（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sticky-xxl-top")]
        StickyXxlTop
    }
}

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
    [EnumCssTarget(HtmlTag.A)]
    [EnumCssGroup]
    [GuidAttribute("4c729803-b51e-4cab-80c1-7872a47404fd")] //0398724c1eb5ab4c80c17872a47404fd
    public enum LinkCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-primary")]
        LinkPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-secondary")]
        LinkSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-success")]
        LinkSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-danger")]
        LinkDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-warning")]
        LinkWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-info")]
        LinkInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-light")]
        LinkLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-dark")]
        LinkDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-body-emphasis")]
        LinkBodyEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "icon-link")]
        IconLink,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "stretched-link")]
        StretchedLink,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-10")]
        LinkOpacity10,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-25")]
        LinkOpacity25,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-50")]
        LinkOpacity50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-75")]
        LinkOpacity75,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-100")]
        LinkOpacity100,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-10-hover")]
        LinkOpacity10Hover,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-25-hover")]
        LinkOpacity25Hover,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-50-hover")]
        LinkOpacity50Hover,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-75-hover")]
        LinkOpacity75Hover,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-opacity-100-hover")]
        LinkOpacity100Hover,
        /// <summary>
        /// 图标链接悬停
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "icon-link-hover")]
        IconLinkHover,
        /// <summary>
        /// 链接下划线偏移 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-1")]
        LinkOffset1,
        /// <summary>
        /// 链接下划线偏移 1（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-1-hover")]
        LinkOffset1Hover,
        /// <summary>
        /// 链接下划线偏移 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-2")]
        LinkOffset2,
        /// <summary>
        /// 链接下划线偏移 2（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-2-hover")]
        LinkOffset2Hover,
        /// <summary>
        /// 链接下划线偏移 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-3")]
        LinkOffset3,
        /// <summary>
        /// 链接下划线偏移 3（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-offset-3-hover")]
        LinkOffset3Hover,
        /// <summary>
        /// 链接下划线
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline")]
        LinkUnderline,
        /// <summary>
        /// 链接下划线颜色-危险
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-danger")]
        LinkUnderlineDanger,
        /// <summary>
        /// 链接下划线颜色-暗色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-dark")]
        LinkUnderlineDark,
        /// <summary>
        /// 链接下划线颜色-信息
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-info")]
        LinkUnderlineInfo,
        /// <summary>
        /// 链接下划线颜色-亮色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-light")]
        LinkUnderlineLight,
        /// <summary>
        /// 链接下划线不透明度 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-0")]
        LinkUnderlineOpacity0,
        /// <summary>
        /// 链接下划线不透明度 0（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-0-hover")]
        LinkUnderlineOpacity0Hover,
        /// <summary>
        /// 链接下划线不透明度 10
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-10")]
        LinkUnderlineOpacity10,
        /// <summary>
        /// 链接下划线不透明度 10（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-10-hover")]
        LinkUnderlineOpacity10Hover,
        /// <summary>
        /// 链接下划线不透明度 100
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-100")]
        LinkUnderlineOpacity100,
        /// <summary>
        /// 链接下划线不透明度 100（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-100-hover")]
        LinkUnderlineOpacity100Hover,
        /// <summary>
        /// 链接下划线不透明度 25
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-25")]
        LinkUnderlineOpacity25,
        /// <summary>
        /// 链接下划线不透明度 25（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-25-hover")]
        LinkUnderlineOpacity25Hover,
        /// <summary>
        /// 链接下划线不透明度 50
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-50")]
        LinkUnderlineOpacity50,
        /// <summary>
        /// 链接下划线不透明度 50（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-50-hover")]
        LinkUnderlineOpacity50Hover,
        /// <summary>
        /// 链接下划线不透明度 75
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-75")]
        LinkUnderlineOpacity75,
        /// <summary>
        /// 链接下划线不透明度 75（悬停）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-opacity-75-hover")]
        LinkUnderlineOpacity75Hover,
        /// <summary>
        /// 链接下划线颜色-主要
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-primary")]
        LinkUnderlinePrimary,
        /// <summary>
        /// 链接下划线颜色-次要
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-secondary")]
        LinkUnderlineSecondary,
        /// <summary>
        /// 链接下划线颜色-成功
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-success")]
        LinkUnderlineSuccess,
        /// <summary>
        /// 链接下划线颜色-警告
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "link-underline-warning")]
        LinkUnderlineWarning
    }
}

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
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [EnumCssGroup]
    [GuidAttribute("dad57403-0e9c-4e1a-b085-e4b230840b8f")] //0374d5da9c0e1a4eb085e4b230840b8f
    public enum ColorCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-primary")]
        TextPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-primary-emphasis")]
        TextPrimaryEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-secondary")]
        TextSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-secondary-emphasis")]
        TextSecondaryEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-success")]
        TextSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-success-emphasis")]
        TextSuccessEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-danger")]
        TextDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-danger-emphasis")]
        TextDangerEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-warning")]
        TextWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-warning-emphasis")]
        TextWarningEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-info")]
        TextInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-info-emphasis")]
        TextInfoEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-light")]
        TextLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-light-emphasis")]
        TextLightEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-dark")]
        TextDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-dark-emphasis")]
        TextDarkEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-body")]
        TextBody,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-body-emphasis")]
        TextBodyEmphasis,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-body-secondary")]
        TextBodySecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-body-tertiary")]
        TextBodyTertiary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-white")]
        TextWhite,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-black-50")]
        TextBlack50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-white-50")]
        TextWhite50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-opacity-75")]
        TextOpacity75,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-opacity-50")]
        TextOpacity50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-opacity-25")]
        TextOpacity25,
        /// <summary>
        /// 文本颜色-黑色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-black")]
        TextBlack,
        /// <summary>
        /// 文本不透明度 100
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-opacity-100")]
        TextOpacity100
    }
}

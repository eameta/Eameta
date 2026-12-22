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
    /// 边框
    /// </summary>
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [EnumCssGroup]
    [GuidAttribute("d1d57403-09e1-413f-94dd-fa80f0bc91df")] //0374d5d1e1093f4194ddfa80f0bc91df
    public enum BorderCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border")]
        Border,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-top")]
        BorderTop,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-end")]
        BorderEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-bottom")]
        BorderBottom,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-start")]
        BorderStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-0")]
        Border0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-top-0")]
        BorderTop0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-end-0")]
        BorderEnd0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-bottom-0")]
        BorderBottom0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-start-0")]
        BorderStart0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-primary")]
        BorderPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-secondary")]
        BorderSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-success")]
        BorderSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-danger")]
        BorderDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-warning")]
        BorderWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-info")]
        BorderInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-light")]
        BorderLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-dark")]
        BorderDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-white")]
        BorderWhite,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded")]
        Rounded,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top")]
        RoundedTop,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end")]
        RoundedRight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom")]
        RoundedBottom,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start")]
        RoundedStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-circle")]
        RoundedCircle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-pill")]
        RoundedPill,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-0")]
        Rounded0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-1")]
        Rounded1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-2")]
        Rounded2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-3")]
        Rounded3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-opacity-75")]
        BorderOpacity75,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-opacity-50")]
        BorderOpacity50,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-opacity-25")]
        BorderOpacity25,
        /// <summary>
        /// 边框宽度 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-1")]
        Border1,
        /// <summary>
        /// 边框宽度 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-2")]
        Border2,
        /// <summary>
        /// 边框宽度 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-3")]
        Border3,
        /// <summary>
        /// 边框宽度 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-4")]
        Border4,
        /// <summary>
        /// 边框宽度 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-5")]
        Border5,
        /// <summary>
        /// 边框颜色-黑色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-black")]
        BorderBlack,
        /// <summary>
        /// 边框颜色-危险（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-danger-subtle")]
        BorderDangerSubtle,
        /// <summary>
        /// 边框颜色-暗色（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-dark-subtle")]
        BorderDarkSubtle,
        /// <summary>
        /// 边框颜色-信息（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-info-subtle")]
        BorderInfoSubtle,
        /// <summary>
        /// 边框颜色-亮色（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-light-subtle")]
        BorderLightSubtle,
        /// <summary>
        /// 边框不透明度 10
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-opacity-10")]
        BorderOpacity10,
        /// <summary>
        /// 边框不透明度 100
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-opacity-100")]
        BorderOpacity100,
        /// <summary>
        /// 边框颜色-主要（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-primary-subtle")]
        BorderPrimarySubtle,
        /// <summary>
        /// 边框颜色-次要（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-secondary-subtle")]
        BorderSecondarySubtle,
        /// <summary>
        /// 边框颜色-成功（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-success-subtle")]
        BorderSuccessSubtle,
        /// <summary>
        /// 边框颜色-警告（柔和）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "border-warning-subtle")]
        BorderWarningSubtle,
        /// <summary>
        /// 圆角 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-4")]
        Rounded4,
        /// <summary>
        /// 圆角 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-5")]
        Rounded5,
        /// <summary>
        /// 底部圆角 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-0")]
        RoundedBottom0,
        /// <summary>
        /// 底部圆角 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-1")]
        RoundedBottom1,
        /// <summary>
        /// 底部圆角 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-2")]
        RoundedBottom2,
        /// <summary>
        /// 底部圆角 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-3")]
        RoundedBottom3,
        /// <summary>
        /// 底部圆角 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-4")]
        RoundedBottom4,
        /// <summary>
        /// 底部圆角 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-5")]
        RoundedBottom5,
        /// <summary>
        /// 底部圆形
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-circle")]
        RoundedBottomCircle,
        /// <summary>
        /// 底部胶囊
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-bottom-pill")]
        RoundedBottomPill,
        /// <summary>
        /// 结束圆角 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-0")]
        RoundedEnd0,
        /// <summary>
        /// 结束圆角 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-1")]
        RoundedEnd1,
        /// <summary>
        /// 结束圆角 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-2")]
        RoundedEnd2,
        /// <summary>
        /// 结束圆角 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-3")]
        RoundedEnd3,
        /// <summary>
        /// 结束圆角 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-4")]
        RoundedEnd4,
        /// <summary>
        /// 结束圆角 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-5")]
        RoundedEnd5,
        /// <summary>
        /// 结束圆形
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-circle")]
        RoundedEndCircle,
        /// <summary>
        /// 结束胶囊
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-end-pill")]
        RoundedEndPill,
        /// <summary>
        /// 起始圆角 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-0")]
        RoundedStart0,
        /// <summary>
        /// 起始圆角 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-1")]
        RoundedStart1,
        /// <summary>
        /// 起始圆角 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-2")]
        RoundedStart2,
        /// <summary>
        /// 起始圆角 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-3")]
        RoundedStart3,
        /// <summary>
        /// 起始圆角 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-4")]
        RoundedStart4,
        /// <summary>
        /// 起始圆角 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-5")]
        RoundedStart5,
        /// <summary>
        /// 起始圆形
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-circle")]
        RoundedStartCircle,
        /// <summary>
        /// 起始胶囊
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-start-pill")]
        RoundedStartPill,
        /// <summary>
        /// 顶部圆角 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-0")]
        RoundedTop0,
        /// <summary>
        /// 顶部圆角 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-1")]
        RoundedTop1,
        /// <summary>
        /// 顶部圆角 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-2")]
        RoundedTop2,
        /// <summary>
        /// 顶部圆角 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-3")]
        RoundedTop3,
        /// <summary>
        /// 顶部圆角 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-4")]
        RoundedTop4,
        /// <summary>
        /// 顶部圆角 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-5")]
        RoundedTop5,
        /// <summary>
        /// 顶部圆形
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-circle")]
        RoundedTopCircle,
        /// <summary>
        /// 顶部胶囊
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "rounded-top-pill")]
        RoundedTopPill
    }
}

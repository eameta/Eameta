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
    /// 间距
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("d2f8e432-690d-56ea-a6c9-638d4f11126f")] //32e4f8d20d69ea56a6c9638d4f11126f
    public enum GapCssName
    {
        /// <summary>
        /// 间距 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-0")]
        Gap0,
        /// <summary>
        /// 间距 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-1")]
        Gap1,
        /// <summary>
        /// 间距 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-2")]
        Gap2,
        /// <summary>
        /// 间距 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-3")]
        Gap3,
        /// <summary>
        /// 间距 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-4")]
        Gap4,
        /// <summary>
        /// 间距 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-5")]
        Gap5,
        /// <summary>
        /// 间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-0")]
        GapLg0,
        /// <summary>
        /// 间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-1")]
        GapLg1,
        /// <summary>
        /// 间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-2")]
        GapLg2,
        /// <summary>
        /// 间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-3")]
        GapLg3,
        /// <summary>
        /// 间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-4")]
        GapLg4,
        /// <summary>
        /// 间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-lg-5")]
        GapLg5,
        /// <summary>
        /// 间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-0")]
        GapMd0,
        /// <summary>
        /// 间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-1")]
        GapMd1,
        /// <summary>
        /// 间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-2")]
        GapMd2,
        /// <summary>
        /// 间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-3")]
        GapMd3,
        /// <summary>
        /// 间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-4")]
        GapMd4,
        /// <summary>
        /// 间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-md-5")]
        GapMd5,
        /// <summary>
        /// 间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-0")]
        GapSm0,
        /// <summary>
        /// 间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-1")]
        GapSm1,
        /// <summary>
        /// 间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-2")]
        GapSm2,
        /// <summary>
        /// 间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-3")]
        GapSm3,
        /// <summary>
        /// 间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-4")]
        GapSm4,
        /// <summary>
        /// 间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-sm-5")]
        GapSm5,
        /// <summary>
        /// 间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-0")]
        GapXl0,
        /// <summary>
        /// 间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-1")]
        GapXl1,
        /// <summary>
        /// 间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-2")]
        GapXl2,
        /// <summary>
        /// 间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-3")]
        GapXl3,
        /// <summary>
        /// 间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-4")]
        GapXl4,
        /// <summary>
        /// 间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xl-5")]
        GapXl5,
        /// <summary>
        /// 间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-0")]
        GapXxl0,
        /// <summary>
        /// 间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-1")]
        GapXxl1,
        /// <summary>
        /// 间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-2")]
        GapXxl2,
        /// <summary>
        /// 间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-3")]
        GapXxl3,
        /// <summary>
        /// 间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-4")]
        GapXxl4,
        /// <summary>
        /// 间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gap-xxl-5")]
        GapXxl5
    }
}

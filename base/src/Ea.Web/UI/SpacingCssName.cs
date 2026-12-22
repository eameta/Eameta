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
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("bfd77403-219e-4038-b5e8-51305342b55d")] //0374d7bf9e213840b5e851305342b55d
    public enum SpacingCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-0")]
        M0,
        /// <summary>
        /// Margin = 0.25rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-1")]
        M1,
        /// <summary>
        /// Margin = 0.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-2")]
        M2,
        /// <summary>
        /// Margin = 1rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-3")]
        M3,
        /// <summary>
        /// Margin = 1.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-4")]
        M4,
        /// <summary>
        /// Margin = 3rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-5")]
        M5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-auto")]
        MAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-0")]
        MT0,
        /// <summary>
        /// Margin top = 0.25rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-1")]
        MT1,
        /// <summary>
        /// Margin top = 0.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-2")]
        MT2,
        /// <summary>
        /// Margin top = 1rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-3")]
        MT3,
        /// <summary>
        /// Margin top = 1.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-4")]
        MT4,
        /// <summary>
        /// Margin top = 3rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-5")]
        MT5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-auto")]
        MTAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-0")]
        MB0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-1")]
        MB1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-2")]
        MB2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-3")]
        MB3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-4")]
        MB4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-5")]
        MB5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-auto")]
        MBAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-0")]
        MS0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-1")]
        MS1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-2")]
        MS2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-3")]
        MS3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-4")]
        MS4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-5")]
        MS5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-auto")]
        MSAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-0")]
        ME0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-1")]
        ME1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-2")]
        ME2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-3")]
        ME3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-4")]
        ME4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-5")]
        ME5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-auto")]
        MEAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-0")]
        MX0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-1")]
        MX1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-2")]
        MX2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-3")]
        MX3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-4")]
        MX4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-5")]
        MX5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-auto")]
        MXAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-0")]
        MY0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-1")]
        MY1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-2")]
        MY2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-3")]
        MY3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-4")]
        MY4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-5")]
        MY5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-auto")]
        MYAuto,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-0")]
        P0,
        /// <summary>
        /// Margin = 0.25rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-1")]
        P1,
        /// <summary>
        /// Margin = 0.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-2")]
        P2,
        /// <summary>
        /// Margin = 1rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-3")]
        P3,
        /// <summary>
        /// Margin = 1.5rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-4")]
        P4,
        /// <summary>
        /// Margin = 3rem
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-5")]
        P5,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-0")]
        PT0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-1")]
        PT1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-2")]
        PT2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-3")]
        PT3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-4")]
        PT4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-5")]
        PT5,
        /// <summary>
        /// 指针事件-自动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-auto")]
        PEAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-0")]
        PB0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-1")]
        PB1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-2")]
        PB2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-3")]
        PB3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-4")]
        PB4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-5")]
        PB5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-0")]
        PS0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-1")]
        PS1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-2")]
        PS2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-3")]
        PS3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-4")]
        PS4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-5")]
        PS5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-0")]
        PE0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-1")]
        PE1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-2")]
        PE2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-3")]
        PE3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-4")]
        PE4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-5")]
        PE5,
        /// <summary>
        /// left + right
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-0")]
        PX0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-1")]
        PX1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-2")]
        PX2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-3")]
        PX3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-4")]
        PX4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-5")]
        PX5,
        /// <summary>
        /// top + bottom
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-0")]
        PY0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-1")]
        PY1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-2")]
        PY2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-3")]
        PY3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-4")]
        PY4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-5")]
        PY5,
        /// <summary>
        /// 外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-0")]
        MLg0,
        /// <summary>
        /// 外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-1")]
        MLg1,
        /// <summary>
        /// 外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-2")]
        MLg2,
        /// <summary>
        /// 外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-3")]
        MLg3,
        /// <summary>
        /// 外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-4")]
        MLg4,
        /// <summary>
        /// 外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-5")]
        MLg5,
        /// <summary>
        /// 外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-lg-auto")]
        MLgAuto,
        /// <summary>
        /// 外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-0")]
        MMd0,
        /// <summary>
        /// 外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-1")]
        MMd1,
        /// <summary>
        /// 外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-2")]
        MMd2,
        /// <summary>
        /// 外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-3")]
        MMd3,
        /// <summary>
        /// 外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-4")]
        MMd4,
        /// <summary>
        /// 外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-5")]
        MMd5,
        /// <summary>
        /// 外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-md-auto")]
        MMdAuto,
        /// <summary>
        /// 外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-0")]
        MSm0,
        /// <summary>
        /// 外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-1")]
        MSm1,
        /// <summary>
        /// 外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-2")]
        MSm2,
        /// <summary>
        /// 外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-3")]
        MSm3,
        /// <summary>
        /// 外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-4")]
        MSm4,
        /// <summary>
        /// 外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-5")]
        MSm5,
        /// <summary>
        /// 外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-sm-auto")]
        MSmAuto,
        /// <summary>
        /// 外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-0")]
        MXl0,
        /// <summary>
        /// 外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-1")]
        MXl1,
        /// <summary>
        /// 外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-2")]
        MXl2,
        /// <summary>
        /// 外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-3")]
        MXl3,
        /// <summary>
        /// 外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-4")]
        MXl4,
        /// <summary>
        /// 外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-5")]
        MXl5,
        /// <summary>
        /// 外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xl-auto")]
        MXlAuto,
        /// <summary>
        /// 外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-0")]
        M_Xxl0,
        /// <summary>
        /// 外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-1")]
        M_Xxl1,
        /// <summary>
        /// 外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-2")]
        M_Xxl2,
        /// <summary>
        /// 外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-3")]
        M_Xxl3,
        /// <summary>
        /// 外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-4")]
        M_Xxl4,
        /// <summary>
        /// 外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-5")]
        M_Xxl5,
        /// <summary>
        /// 外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "m-xxl-auto")]
        M_XxlAuto,
        /// <summary>
        /// 下外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-0")]
        MBLg0,
        /// <summary>
        /// 下外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-1")]
        MBLg1,
        /// <summary>
        /// 下外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-2")]
        MBLg2,
        /// <summary>
        /// 下外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-3")]
        MBLg3,
        /// <summary>
        /// 下外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-4")]
        MBLg4,
        /// <summary>
        /// 下外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-5")]
        MBLg5,
        /// <summary>
        /// 下外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-lg-auto")]
        MBLgAuto,
        /// <summary>
        /// 下外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-0")]
        MBMd0,
        /// <summary>
        /// 下外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-1")]
        MBMd1,
        /// <summary>
        /// 下外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-2")]
        MBMd2,
        /// <summary>
        /// 下外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-3")]
        MBMd3,
        /// <summary>
        /// 下外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-4")]
        MBMd4,
        /// <summary>
        /// 下外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-5")]
        MBMd5,
        /// <summary>
        /// 下外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-md-auto")]
        MBMdAuto,
        /// <summary>
        /// 下外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-0")]
        MBSm0,
        /// <summary>
        /// 下外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-1")]
        MBSm1,
        /// <summary>
        /// 下外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-2")]
        MBSm2,
        /// <summary>
        /// 下外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-3")]
        MBSm3,
        /// <summary>
        /// 下外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-4")]
        MBSm4,
        /// <summary>
        /// 下外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-5")]
        MBSm5,
        /// <summary>
        /// 下外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-sm-auto")]
        MBSmAuto,
        /// <summary>
        /// 下外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-0")]
        MBXl0,
        /// <summary>
        /// 下外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-1")]
        MBXl1,
        /// <summary>
        /// 下外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-2")]
        MBXl2,
        /// <summary>
        /// 下外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-3")]
        MBXl3,
        /// <summary>
        /// 下外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-4")]
        MBXl4,
        /// <summary>
        /// 下外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-5")]
        MBXl5,
        /// <summary>
        /// 下外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xl-auto")]
        MBXlAuto,
        /// <summary>
        /// 下外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-0")]
        MBXxl0,
        /// <summary>
        /// 下外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-1")]
        MBXxl1,
        /// <summary>
        /// 下外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-2")]
        MBXxl2,
        /// <summary>
        /// 下外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-3")]
        MBXxl3,
        /// <summary>
        /// 下外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-4")]
        MBXxl4,
        /// <summary>
        /// 下外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-5")]
        MBXxl5,
        /// <summary>
        /// 下外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mb-xxl-auto")]
        MBXxlAuto,
        /// <summary>
        /// 结束外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-0")]
        MELg0,
        /// <summary>
        /// 结束外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-1")]
        MELg1,
        /// <summary>
        /// 结束外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-2")]
        MELg2,
        /// <summary>
        /// 结束外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-3")]
        MELg3,
        /// <summary>
        /// 结束外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-4")]
        MELg4,
        /// <summary>
        /// 结束外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-5")]
        MELg5,
        /// <summary>
        /// 结束外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-lg-auto")]
        MELgAuto,
        /// <summary>
        /// 结束外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-0")]
        MEMd0,
        /// <summary>
        /// 结束外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-1")]
        MEMd1,
        /// <summary>
        /// 结束外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-2")]
        MEMd2,
        /// <summary>
        /// 结束外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-3")]
        MEMd3,
        /// <summary>
        /// 结束外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-4")]
        MEMd4,
        /// <summary>
        /// 结束外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-5")]
        MEMd5,
        /// <summary>
        /// 结束外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-md-auto")]
        MEMdAuto,
        /// <summary>
        /// 结束外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-0")]
        MESm0,
        /// <summary>
        /// 结束外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-1")]
        MESm1,
        /// <summary>
        /// 结束外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-2")]
        MESm2,
        /// <summary>
        /// 结束外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-3")]
        MESm3,
        /// <summary>
        /// 结束外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-4")]
        MESm4,
        /// <summary>
        /// 结束外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-5")]
        MESm5,
        /// <summary>
        /// 结束外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-sm-auto")]
        MESmAuto,
        /// <summary>
        /// 结束外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-0")]
        MEXl0,
        /// <summary>
        /// 结束外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-1")]
        MEXl1,
        /// <summary>
        /// 结束外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-2")]
        MEXl2,
        /// <summary>
        /// 结束外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-3")]
        MEXl3,
        /// <summary>
        /// 结束外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-4")]
        MEXl4,
        /// <summary>
        /// 结束外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-5")]
        MEXl5,
        /// <summary>
        /// 结束外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xl-auto")]
        MEXlAuto,
        /// <summary>
        /// 结束外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-0")]
        MEXxl0,
        /// <summary>
        /// 结束外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-1")]
        MEXxl1,
        /// <summary>
        /// 结束外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-2")]
        MEXxl2,
        /// <summary>
        /// 结束外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-3")]
        MEXxl3,
        /// <summary>
        /// 结束外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-4")]
        MEXxl4,
        /// <summary>
        /// 结束外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-5")]
        MEXxl5,
        /// <summary>
        /// 结束外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "me-xxl-auto")]
        MEXxlAuto,
        /// <summary>
        /// 起始外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-0")]
        MSLg0,
        /// <summary>
        /// 起始外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-1")]
        MSLg1,
        /// <summary>
        /// 起始外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-2")]
        MSLg2,
        /// <summary>
        /// 起始外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-3")]
        MSLg3,
        /// <summary>
        /// 起始外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-4")]
        MSLg4,
        /// <summary>
        /// 起始外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-5")]
        MSLg5,
        /// <summary>
        /// 起始外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-lg-auto")]
        MSLgAuto,
        /// <summary>
        /// 起始外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-0")]
        MSMd0,
        /// <summary>
        /// 起始外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-1")]
        MSMd1,
        /// <summary>
        /// 起始外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-2")]
        MSMd2,
        /// <summary>
        /// 起始外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-3")]
        MSMd3,
        /// <summary>
        /// 起始外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-4")]
        MSMd4,
        /// <summary>
        /// 起始外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-5")]
        MSMd5,
        /// <summary>
        /// 起始外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-md-auto")]
        MSMdAuto,
        /// <summary>
        /// 起始外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-0")]
        MSSm0,
        /// <summary>
        /// 起始外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-1")]
        MSSm1,
        /// <summary>
        /// 起始外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-2")]
        MSSm2,
        /// <summary>
        /// 起始外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-3")]
        MSSm3,
        /// <summary>
        /// 起始外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-4")]
        MSSm4,
        /// <summary>
        /// 起始外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-5")]
        MSSm5,
        /// <summary>
        /// 起始外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-sm-auto")]
        MSSmAuto,
        /// <summary>
        /// 起始外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-0")]
        MSXl0,
        /// <summary>
        /// 起始外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-1")]
        MSXl1,
        /// <summary>
        /// 起始外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-2")]
        MSXl2,
        /// <summary>
        /// 起始外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-3")]
        MSXl3,
        /// <summary>
        /// 起始外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-4")]
        MSXl4,
        /// <summary>
        /// 起始外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-5")]
        MSXl5,
        /// <summary>
        /// 起始外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xl-auto")]
        MSXlAuto,
        /// <summary>
        /// 起始外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-0")]
        MSXxl0,
        /// <summary>
        /// 起始外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-1")]
        MSXxl1,
        /// <summary>
        /// 起始外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-2")]
        MSXxl2,
        /// <summary>
        /// 起始外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-3")]
        MSXxl3,
        /// <summary>
        /// 起始外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-4")]
        MSXxl4,
        /// <summary>
        /// 起始外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-5")]
        MSXxl5,
        /// <summary>
        /// 起始外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ms-xxl-auto")]
        MSXxlAuto,
        /// <summary>
        /// 上外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-0")]
        MTLg0,
        /// <summary>
        /// 上外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-1")]
        MTLg1,
        /// <summary>
        /// 上外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-2")]
        MTLg2,
        /// <summary>
        /// 上外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-3")]
        MTLg3,
        /// <summary>
        /// 上外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-4")]
        MTLg4,
        /// <summary>
        /// 上外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-5")]
        MTLg5,
        /// <summary>
        /// 上外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-lg-auto")]
        MTLgAuto,
        /// <summary>
        /// 上外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-0")]
        MTMd0,
        /// <summary>
        /// 上外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-1")]
        MTMd1,
        /// <summary>
        /// 上外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-2")]
        MTMd2,
        /// <summary>
        /// 上外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-3")]
        MTMd3,
        /// <summary>
        /// 上外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-4")]
        MTMd4,
        /// <summary>
        /// 上外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-5")]
        MTMd5,
        /// <summary>
        /// 上外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-md-auto")]
        MTMdAuto,
        /// <summary>
        /// 上外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-0")]
        MTSm0,
        /// <summary>
        /// 上外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-1")]
        MTSm1,
        /// <summary>
        /// 上外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-2")]
        MTSm2,
        /// <summary>
        /// 上外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-3")]
        MTSm3,
        /// <summary>
        /// 上外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-4")]
        MTSm4,
        /// <summary>
        /// 上外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-5")]
        MTSm5,
        /// <summary>
        /// 上外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-sm-auto")]
        MTSmAuto,
        /// <summary>
        /// 上外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-0")]
        MTXl0,
        /// <summary>
        /// 上外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-1")]
        MTXl1,
        /// <summary>
        /// 上外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-2")]
        MTXl2,
        /// <summary>
        /// 上外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-3")]
        MTXl3,
        /// <summary>
        /// 上外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-4")]
        MTXl4,
        /// <summary>
        /// 上外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-5")]
        MTXl5,
        /// <summary>
        /// 上外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xl-auto")]
        MTXlAuto,
        /// <summary>
        /// 上外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-0")]
        MTXxl0,
        /// <summary>
        /// 上外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-1")]
        MTXxl1,
        /// <summary>
        /// 上外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-2")]
        MTXxl2,
        /// <summary>
        /// 上外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-3")]
        MTXxl3,
        /// <summary>
        /// 上外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-4")]
        MTXxl4,
        /// <summary>
        /// 上外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-5")]
        MTXxl5,
        /// <summary>
        /// 上外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mt-xxl-auto")]
        MTXxlAuto,
        /// <summary>
        /// 左右外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-0")]
        MXLg0,
        /// <summary>
        /// 左右外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-1")]
        MXLg1,
        /// <summary>
        /// 左右外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-2")]
        MXLg2,
        /// <summary>
        /// 左右外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-3")]
        MXLg3,
        /// <summary>
        /// 左右外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-4")]
        MXLg4,
        /// <summary>
        /// 左右外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-5")]
        MXLg5,
        /// <summary>
        /// 左右外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-lg-auto")]
        MXLgAuto,
        /// <summary>
        /// 左右外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-0")]
        MXMd0,
        /// <summary>
        /// 左右外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-1")]
        MXMd1,
        /// <summary>
        /// 左右外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-2")]
        MXMd2,
        /// <summary>
        /// 左右外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-3")]
        MXMd3,
        /// <summary>
        /// 左右外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-4")]
        MXMd4,
        /// <summary>
        /// 左右外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-5")]
        MXMd5,
        /// <summary>
        /// 左右外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-md-auto")]
        MXMdAuto,
        /// <summary>
        /// 左右外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-0")]
        MXSm0,
        /// <summary>
        /// 左右外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-1")]
        MXSm1,
        /// <summary>
        /// 左右外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-2")]
        MXSm2,
        /// <summary>
        /// 左右外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-3")]
        MXSm3,
        /// <summary>
        /// 左右外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-4")]
        MXSm4,
        /// <summary>
        /// 左右外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-5")]
        MXSm5,
        /// <summary>
        /// 左右外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-sm-auto")]
        MXSmAuto,
        /// <summary>
        /// 左右外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-0")]
        MXXl0,
        /// <summary>
        /// 左右外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-1")]
        MXXl1,
        /// <summary>
        /// 左右外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-2")]
        MXXl2,
        /// <summary>
        /// 左右外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-3")]
        MXXl3,
        /// <summary>
        /// 左右外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-4")]
        MXXl4,
        /// <summary>
        /// 左右外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-5")]
        MXXl5,
        /// <summary>
        /// 左右外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xl-auto")]
        MXXlAuto,
        /// <summary>
        /// 左右外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-0")]
        MXXxl0,
        /// <summary>
        /// 左右外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-1")]
        MXXxl1,
        /// <summary>
        /// 左右外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-2")]
        MXXxl2,
        /// <summary>
        /// 左右外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-3")]
        MXXxl3,
        /// <summary>
        /// 左右外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-4")]
        MXXxl4,
        /// <summary>
        /// 左右外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-5")]
        MXXxl5,
        /// <summary>
        /// 左右外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mx-xxl-auto")]
        MXXxlAuto,
        /// <summary>
        /// 上下外边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-0")]
        MYLg0,
        /// <summary>
        /// 上下外边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-1")]
        MYLg1,
        /// <summary>
        /// 上下外边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-2")]
        MYLg2,
        /// <summary>
        /// 上下外边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-3")]
        MYLg3,
        /// <summary>
        /// 上下外边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-4")]
        MYLg4,
        /// <summary>
        /// 上下外边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-5")]
        MYLg5,
        /// <summary>
        /// 上下外边距 自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-lg-auto")]
        MYLgAuto,
        /// <summary>
        /// 上下外边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-0")]
        MYMd0,
        /// <summary>
        /// 上下外边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-1")]
        MYMd1,
        /// <summary>
        /// 上下外边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-2")]
        MYMd2,
        /// <summary>
        /// 上下外边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-3")]
        MYMd3,
        /// <summary>
        /// 上下外边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-4")]
        MYMd4,
        /// <summary>
        /// 上下外边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-5")]
        MYMd5,
        /// <summary>
        /// 上下外边距 自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-md-auto")]
        MYMdAuto,
        /// <summary>
        /// 上下外边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-0")]
        MYSm0,
        /// <summary>
        /// 上下外边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-1")]
        MYSm1,
        /// <summary>
        /// 上下外边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-2")]
        MYSm2,
        /// <summary>
        /// 上下外边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-3")]
        MYSm3,
        /// <summary>
        /// 上下外边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-4")]
        MYSm4,
        /// <summary>
        /// 上下外边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-5")]
        MYSm5,
        /// <summary>
        /// 上下外边距 自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-sm-auto")]
        MYSmAuto,
        /// <summary>
        /// 上下外边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-0")]
        MYXl0,
        /// <summary>
        /// 上下外边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-1")]
        MYXl1,
        /// <summary>
        /// 上下外边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-2")]
        MYXl2,
        /// <summary>
        /// 上下外边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-3")]
        MYXl3,
        /// <summary>
        /// 上下外边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-4")]
        MYXl4,
        /// <summary>
        /// 上下外边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-5")]
        MYXl5,
        /// <summary>
        /// 上下外边距 自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xl-auto")]
        MYXlAuto,
        /// <summary>
        /// 上下外边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-0")]
        MYXxl0,
        /// <summary>
        /// 上下外边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-1")]
        MYXxl1,
        /// <summary>
        /// 上下外边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-2")]
        MYXxl2,
        /// <summary>
        /// 上下外边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-3")]
        MYXxl3,
        /// <summary>
        /// 上下外边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-4")]
        MYXxl4,
        /// <summary>
        /// 上下外边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-5")]
        MYXxl5,
        /// <summary>
        /// 上下外边距 自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "my-xxl-auto")]
        MYXxlAuto,
        /// <summary>
        /// 内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-0")]
        PLg0,
        /// <summary>
        /// 内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-1")]
        PLg1,
        /// <summary>
        /// 内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-2")]
        PLg2,
        /// <summary>
        /// 内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-3")]
        PLg3,
        /// <summary>
        /// 内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-4")]
        PLg4,
        /// <summary>
        /// 内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-lg-5")]
        PLg5,
        /// <summary>
        /// 内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-0")]
        PMd0,
        /// <summary>
        /// 内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-1")]
        PMd1,
        /// <summary>
        /// 内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-2")]
        PMd2,
        /// <summary>
        /// 内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-3")]
        PMd3,
        /// <summary>
        /// 内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-4")]
        PMd4,
        /// <summary>
        /// 内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-md-5")]
        PMd5,
        /// <summary>
        /// 内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-0")]
        PSm0,
        /// <summary>
        /// 内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-1")]
        PSm1,
        /// <summary>
        /// 内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-2")]
        PSm2,
        /// <summary>
        /// 内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-3")]
        PSm3,
        /// <summary>
        /// 内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-4")]
        PSm4,
        /// <summary>
        /// 内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-sm-5")]
        PSm5,
        /// <summary>
        /// 内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-0")]
        PXl0,
        /// <summary>
        /// 内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-1")]
        PXl1,
        /// <summary>
        /// 内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-2")]
        PXl2,
        /// <summary>
        /// 内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-3")]
        PXl3,
        /// <summary>
        /// 内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-4")]
        PXl4,
        /// <summary>
        /// 内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xl-5")]
        PXl5,
        /// <summary>
        /// 内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-0")]
        P_Xxl0,
        /// <summary>
        /// 内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-1")]
        P_Xxl1,
        /// <summary>
        /// 内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-2")]
        P_Xxl2,
        /// <summary>
        /// 内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-3")]
        P_Xxl3,
        /// <summary>
        /// 内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-4")]
        P_Xxl4,
        /// <summary>
        /// 内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "p-xxl-5")]
        P_Xxl5,
        /// <summary>
        /// 下内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-0")]
        PBLg0,
        /// <summary>
        /// 下内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-1")]
        PBLg1,
        /// <summary>
        /// 下内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-2")]
        PBLg2,
        /// <summary>
        /// 下内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-3")]
        PBLg3,
        /// <summary>
        /// 下内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-4")]
        PBLg4,
        /// <summary>
        /// 下内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-lg-5")]
        PBLg5,
        /// <summary>
        /// 下内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-0")]
        PBMd0,
        /// <summary>
        /// 下内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-1")]
        PBMd1,
        /// <summary>
        /// 下内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-2")]
        PBMd2,
        /// <summary>
        /// 下内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-3")]
        PBMd3,
        /// <summary>
        /// 下内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-4")]
        PBMd4,
        /// <summary>
        /// 下内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-md-5")]
        PBMd5,
        /// <summary>
        /// 下内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-0")]
        PBSm0,
        /// <summary>
        /// 下内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-1")]
        PBSm1,
        /// <summary>
        /// 下内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-2")]
        PBSm2,
        /// <summary>
        /// 下内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-3")]
        PBSm3,
        /// <summary>
        /// 下内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-4")]
        PBSm4,
        /// <summary>
        /// 下内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-sm-5")]
        PBSm5,
        /// <summary>
        /// 下内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-0")]
        PBXl0,
        /// <summary>
        /// 下内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-1")]
        PBXl1,
        /// <summary>
        /// 下内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-2")]
        PBXl2,
        /// <summary>
        /// 下内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-3")]
        PBXl3,
        /// <summary>
        /// 下内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-4")]
        PBXl4,
        /// <summary>
        /// 下内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xl-5")]
        PBXl5,
        /// <summary>
        /// 下内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-0")]
        PBXxl0,
        /// <summary>
        /// 下内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-1")]
        PBXxl1,
        /// <summary>
        /// 下内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-2")]
        PBXxl2,
        /// <summary>
        /// 下内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-3")]
        PBXxl3,
        /// <summary>
        /// 下内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-4")]
        PBXxl4,
        /// <summary>
        /// 下内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pb-xxl-5")]
        PBXxl5,
        /// <summary>
        /// 结束内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-0")]
        PELg0,
        /// <summary>
        /// 结束内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-1")]
        PELg1,
        /// <summary>
        /// 结束内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-2")]
        PELg2,
        /// <summary>
        /// 结束内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-3")]
        PELg3,
        /// <summary>
        /// 结束内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-4")]
        PELg4,
        /// <summary>
        /// 结束内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-lg-5")]
        PELg5,
        /// <summary>
        /// 结束内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-0")]
        PEMd0,
        /// <summary>
        /// 结束内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-1")]
        PEMd1,
        /// <summary>
        /// 结束内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-2")]
        PEMd2,
        /// <summary>
        /// 结束内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-3")]
        PEMd3,
        /// <summary>
        /// 结束内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-4")]
        PEMd4,
        /// <summary>
        /// 结束内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-md-5")]
        PEMd5,
        /// <summary>
        /// 指针事件-禁用
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-none")]
        PENone,
        /// <summary>
        /// 结束内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-0")]
        PESm0,
        /// <summary>
        /// 结束内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-1")]
        PESm1,
        /// <summary>
        /// 结束内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-2")]
        PESm2,
        /// <summary>
        /// 结束内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-3")]
        PESm3,
        /// <summary>
        /// 结束内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-4")]
        PESm4,
        /// <summary>
        /// 结束内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-sm-5")]
        PESm5,
        /// <summary>
        /// 结束内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-0")]
        PEXl0,
        /// <summary>
        /// 结束内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-1")]
        PEXl1,
        /// <summary>
        /// 结束内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-2")]
        PEXl2,
        /// <summary>
        /// 结束内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-3")]
        PEXl3,
        /// <summary>
        /// 结束内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-4")]
        PEXl4,
        /// <summary>
        /// 结束内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xl-5")]
        PEXl5,
        /// <summary>
        /// 结束内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-0")]
        PEXxl0,
        /// <summary>
        /// 结束内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-1")]
        PEXxl1,
        /// <summary>
        /// 结束内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-2")]
        PEXxl2,
        /// <summary>
        /// 结束内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-3")]
        PEXxl3,
        /// <summary>
        /// 结束内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-4")]
        PEXxl4,
        /// <summary>
        /// 结束内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-xxl-5")]
        PEXxl5,
        /// <summary>
        /// 指针事件启用
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pointer-event")]
        PointerEvent,
        /// <summary>
        /// 起始内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-0")]
        PSLg0,
        /// <summary>
        /// 起始内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-1")]
        PSLg1,
        /// <summary>
        /// 起始内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-2")]
        PSLg2,
        /// <summary>
        /// 起始内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-3")]
        PSLg3,
        /// <summary>
        /// 起始内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-4")]
        PSLg4,
        /// <summary>
        /// 起始内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-lg-5")]
        PSLg5,
        /// <summary>
        /// 起始内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-0")]
        PSMd0,
        /// <summary>
        /// 起始内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-1")]
        PSMd1,
        /// <summary>
        /// 起始内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-2")]
        PSMd2,
        /// <summary>
        /// 起始内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-3")]
        PSMd3,
        /// <summary>
        /// 起始内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-4")]
        PSMd4,
        /// <summary>
        /// 起始内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-md-5")]
        PSMd5,
        /// <summary>
        /// 起始内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-0")]
        PSSm0,
        /// <summary>
        /// 起始内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-1")]
        PSSm1,
        /// <summary>
        /// 起始内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-2")]
        PSSm2,
        /// <summary>
        /// 起始内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-3")]
        PSSm3,
        /// <summary>
        /// 起始内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-4")]
        PSSm4,
        /// <summary>
        /// 起始内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-sm-5")]
        PSSm5,
        /// <summary>
        /// 起始内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-0")]
        PSXl0,
        /// <summary>
        /// 起始内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-1")]
        PSXl1,
        /// <summary>
        /// 起始内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-2")]
        PSXl2,
        /// <summary>
        /// 起始内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-3")]
        PSXl3,
        /// <summary>
        /// 起始内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-4")]
        PSXl4,
        /// <summary>
        /// 起始内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xl-5")]
        PSXl5,
        /// <summary>
        /// 起始内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-0")]
        PSXxl0,
        /// <summary>
        /// 起始内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-1")]
        PSXxl1,
        /// <summary>
        /// 起始内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-2")]
        PSXxl2,
        /// <summary>
        /// 起始内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-3")]
        PSXxl3,
        /// <summary>
        /// 起始内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-4")]
        PSXxl4,
        /// <summary>
        /// 起始内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ps-xxl-5")]
        PSXxl5,
        /// <summary>
        /// 上内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-0")]
        PTLg0,
        /// <summary>
        /// 上内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-1")]
        PTLg1,
        /// <summary>
        /// 上内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-2")]
        PTLg2,
        /// <summary>
        /// 上内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-3")]
        PTLg3,
        /// <summary>
        /// 上内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-4")]
        PTLg4,
        /// <summary>
        /// 上内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-lg-5")]
        PTLg5,
        /// <summary>
        /// 上内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-0")]
        PTMd0,
        /// <summary>
        /// 上内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-1")]
        PTMd1,
        /// <summary>
        /// 上内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-2")]
        PTMd2,
        /// <summary>
        /// 上内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-3")]
        PTMd3,
        /// <summary>
        /// 上内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-4")]
        PTMd4,
        /// <summary>
        /// 上内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-md-5")]
        PTMd5,
        /// <summary>
        /// 上内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-0")]
        PTSm0,
        /// <summary>
        /// 上内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-1")]
        PTSm1,
        /// <summary>
        /// 上内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-2")]
        PTSm2,
        /// <summary>
        /// 上内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-3")]
        PTSm3,
        /// <summary>
        /// 上内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-4")]
        PTSm4,
        /// <summary>
        /// 上内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-sm-5")]
        PTSm5,
        /// <summary>
        /// 上内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-0")]
        PTXl0,
        /// <summary>
        /// 上内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-1")]
        PTXl1,
        /// <summary>
        /// 上内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-2")]
        PTXl2,
        /// <summary>
        /// 上内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-3")]
        PTXl3,
        /// <summary>
        /// 上内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-4")]
        PTXl4,
        /// <summary>
        /// 上内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xl-5")]
        PTXl5,
        /// <summary>
        /// 上内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-0")]
        PTXxl0,
        /// <summary>
        /// 上内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-1")]
        PTXxl1,
        /// <summary>
        /// 上内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-2")]
        PTXxl2,
        /// <summary>
        /// 上内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-3")]
        PTXxl3,
        /// <summary>
        /// 上内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-4")]
        PTXxl4,
        /// <summary>
        /// 上内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-xxl-5")]
        PTXxl5,
        /// <summary>
        /// 左右内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-0")]
        PXLg0,
        /// <summary>
        /// 左右内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-1")]
        PXLg1,
        /// <summary>
        /// 左右内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-2")]
        PXLg2,
        /// <summary>
        /// 左右内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-3")]
        PXLg3,
        /// <summary>
        /// 左右内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-4")]
        PXLg4,
        /// <summary>
        /// 左右内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-lg-5")]
        PXLg5,
        /// <summary>
        /// 左右内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-0")]
        PXMd0,
        /// <summary>
        /// 左右内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-1")]
        PXMd1,
        /// <summary>
        /// 左右内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-2")]
        PXMd2,
        /// <summary>
        /// 左右内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-3")]
        PXMd3,
        /// <summary>
        /// 左右内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-4")]
        PXMd4,
        /// <summary>
        /// 左右内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-md-5")]
        PXMd5,
        /// <summary>
        /// 左右内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-0")]
        PXSm0,
        /// <summary>
        /// 左右内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-1")]
        PXSm1,
        /// <summary>
        /// 左右内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-2")]
        PXSm2,
        /// <summary>
        /// 左右内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-3")]
        PXSm3,
        /// <summary>
        /// 左右内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-4")]
        PXSm4,
        /// <summary>
        /// 左右内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-sm-5")]
        PXSm5,
        /// <summary>
        /// 左右内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-0")]
        PXXl0,
        /// <summary>
        /// 左右内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-1")]
        PXXl1,
        /// <summary>
        /// 左右内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-2")]
        PXXl2,
        /// <summary>
        /// 左右内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-3")]
        PXXl3,
        /// <summary>
        /// 左右内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-4")]
        PXXl4,
        /// <summary>
        /// 左右内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xl-5")]
        PXXl5,
        /// <summary>
        /// 左右内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-0")]
        PXXxl0,
        /// <summary>
        /// 左右内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-1")]
        PXXxl1,
        /// <summary>
        /// 左右内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-2")]
        PXXxl2,
        /// <summary>
        /// 左右内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-3")]
        PXXxl3,
        /// <summary>
        /// 左右内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-4")]
        PXXxl4,
        /// <summary>
        /// 左右内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-xxl-5")]
        PXXxl5,
        /// <summary>
        /// 上下内边距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-0")]
        PYLg0,
        /// <summary>
        /// 上下内边距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-1")]
        PYLg1,
        /// <summary>
        /// 上下内边距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-2")]
        PYLg2,
        /// <summary>
        /// 上下内边距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-3")]
        PYLg3,
        /// <summary>
        /// 上下内边距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-4")]
        PYLg4,
        /// <summary>
        /// 上下内边距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-lg-5")]
        PYLg5,
        /// <summary>
        /// 上下内边距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-0")]
        PYMd0,
        /// <summary>
        /// 上下内边距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-1")]
        PYMd1,
        /// <summary>
        /// 上下内边距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-2")]
        PYMd2,
        /// <summary>
        /// 上下内边距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-3")]
        PYMd3,
        /// <summary>
        /// 上下内边距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-4")]
        PYMd4,
        /// <summary>
        /// 上下内边距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-md-5")]
        PYMd5,
        /// <summary>
        /// 上下内边距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-0")]
        PYSm0,
        /// <summary>
        /// 上下内边距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-1")]
        PYSm1,
        /// <summary>
        /// 上下内边距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-2")]
        PYSm2,
        /// <summary>
        /// 上下内边距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-3")]
        PYSm3,
        /// <summary>
        /// 上下内边距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-4")]
        PYSm4,
        /// <summary>
        /// 上下内边距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-sm-5")]
        PYSm5,
        /// <summary>
        /// 上下内边距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-0")]
        PYXl0,
        /// <summary>
        /// 上下内边距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-1")]
        PYXl1,
        /// <summary>
        /// 上下内边距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-2")]
        PYXl2,
        /// <summary>
        /// 上下内边距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-3")]
        PYXl3,
        /// <summary>
        /// 上下内边距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-4")]
        PYXl4,
        /// <summary>
        /// 上下内边距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xl-5")]
        PYXl5,
        /// <summary>
        /// 上下内边距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-0")]
        PYXxl0,
        /// <summary>
        /// 上下内边距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-1")]
        PYXxl1,
        /// <summary>
        /// 上下内边距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-2")]
        PYXxl2,
        /// <summary>
        /// 上下内边距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-3")]
        PYXxl3,
        /// <summary>
        /// 上下内边距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-4")]
        PYXxl4,
        /// <summary>
        /// 上下内边距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-xxl-5")]
        PYXxl5
    }
}

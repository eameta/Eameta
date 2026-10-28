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
        [EnumCssName(EnumCssType.Inbuilt, "p-auto")]
        PAuto,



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
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pt-auto")]
        PTAuto,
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
        [EnumCssName(EnumCssType.Inbuilt, "pb-auto")]
        PBAuto,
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
        [EnumCssName(EnumCssType.Inbuilt, "ps-auto")]
        PSAuto,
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
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pe-auto")]
        PEAuto,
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
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "px-auto")]
        PXAuto,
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
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "py-auto")]
        PYAuto
    }
}

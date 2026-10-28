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
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [EnumCssGroup]
    [GuidAttribute("b5d77403-09cd-4b88-8e12-533f1be10759")] //0374d7b5cd09884b8e12533f1be10759
    public enum LayoutCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-fluid")]
        ContainerFluid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container")]
        Container,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-sm")]
        ContainerSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-md")]
        ContainerMd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-lg")]
        ContainerLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-xl")]
        ContainerXl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "container-xxl")]
        ContainerXxl,

        [EnumCssName(EnumCssType.Inbuilt, "col")]
        Col,
        [EnumCssName(EnumCssType.Inbuilt, "col-auto")]
        ColAuto,
        [EnumCssName(EnumCssType.Inbuilt, "col-1")]
        Col1,
        [EnumCssName(EnumCssType.Inbuilt, "col-2")]
        Col2,
        [EnumCssName(EnumCssType.Inbuilt, "col-3")]
        Col3,
        [EnumCssName(EnumCssType.Inbuilt, "col-4")]
        Col4,
        [EnumCssName(EnumCssType.Inbuilt, "col-5")]
        Col5,
        [EnumCssName(EnumCssType.Inbuilt, "col-6")]
        Col6,
        [EnumCssName(EnumCssType.Inbuilt, "col-7")]
        Col7,
        [EnumCssName(EnumCssType.Inbuilt, "col-8")]
        Col8,
        [EnumCssName(EnumCssType.Inbuilt, "col-9")]
        Col9,
        [EnumCssName(EnumCssType.Inbuilt, "col-10")]
        Col10,
        [EnumCssName(EnumCssType.Inbuilt, "col-11")]
        Col11,
        [EnumCssName(EnumCssType.Inbuilt, "col-12")]
        Col12,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm")]
        ColSm,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-auto")]
        ColSmAuto,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-1")]
        ColSm1,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-2")]
        ColSm2,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-3")]
        ColSm3,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-4")]
        ColSm4,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-5")]
        ColSm5,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-6")]
        ColSm6,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-7")]
        ColSm7,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-8")]
        ColSm8,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-9")]
        ColSm9,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-10")]
        ColSm10,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-11")]
        ColSm11,
        [EnumCssName(EnumCssType.Inbuilt, "col-sm-12")]
        ColSm12,
        [EnumCssName(EnumCssType.Inbuilt, "col-md")]
        ColMd,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-auto")]
        ColMdAuto,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-1")]
        ColMd1,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-2")]
        ColMd2,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-3")]
        ColMd3,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-4")]
        ColMd4,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-5")]
        ColMd5,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-6")]
        ColMd6,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-7")]
        ColMd7,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-8")]
        ColMd8,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-9")]
        ColMd9,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-10")]
        ColMd10,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-11")]
        ColMd11,
        [EnumCssName(EnumCssType.Inbuilt, "col-md-12")]
        ColMd12,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg")]
        ColLg,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-auto")]
        ColLgAuto,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-1")]
        ColLg1,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-2")]
        ColLg2,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-3")]
        ColLg3,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-4")]
        ColLg4,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-5")]
        ColLg5,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-6")]
        ColLg6,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-7")]
        ColLg7,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-8")]
        ColLg8,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-9")]
        ColLg9,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-10")]
        ColLg10,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-11")]
        ColLg11,
        [EnumCssName(EnumCssType.Inbuilt, "col-lg-12")]
        ColLg12,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl")]
        ColXl,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-auto")]
        ColXlAuto,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-1")]
        ColXl1,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-2")]
        ColXl2,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-3")]
        ColXl3,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-4")]
        ColXl4,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-5")]
        ColXl5,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-6")]
        ColXl6,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-7")]
        ColXl7,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-8")]
        ColXl8,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-9")]
        ColXl9,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-10")]
        ColXl10,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-11")]
        ColXl11,
        [EnumCssName(EnumCssType.Inbuilt, "col-xl-12")]
        ColXl12,

        /// <summary>
        /// 无间隔
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "no-gutters")]
        NoGutters,


        [EnumCssName(EnumCssType.Inbuilt, "offset-0")]
        Offset0,
        [EnumCssName(EnumCssType.Inbuilt, "offset-1")]
        Offset1,
        [EnumCssName(EnumCssType.Inbuilt, "offset-2")]
        Offset2,
        [EnumCssName(EnumCssType.Inbuilt, "offset-3")]
        Offset3,
        [EnumCssName(EnumCssType.Inbuilt, "offset-4")]
        Offset4,
        [EnumCssName(EnumCssType.Inbuilt, "offset-5")]
        Offset5,
        [EnumCssName(EnumCssType.Inbuilt, "offset-6")]
        Offset6,
        [EnumCssName(EnumCssType.Inbuilt, "offset-7")]
        Offset7,
        [EnumCssName(EnumCssType.Inbuilt, "offset-8")]
        Offset8,
        [EnumCssName(EnumCssType.Inbuilt, "offset-9")]
        Offset9,
        [EnumCssName(EnumCssType.Inbuilt, "offset-10")]
        Offset10,
        [EnumCssName(EnumCssType.Inbuilt, "offset-11")]
        Offset11,
        [EnumCssName(EnumCssType.Inbuilt, "offset-12")]
        Offset12,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-0")]
        OffsetSm0,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-1")]
        OffsetSm1,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-2")]
        OffsetSm2,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-3")]
        OffsetSm3,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-4")]
        OffsetSm4,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-5")]
        OffsetSm5,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-6")]
        OffsetSm6,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-7")]
        OffsetSm7,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-8")]
        OffsetSm8,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-9")]
        OffsetSm9,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-10")]
        OffsetSm10,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-11")]
        OffsetSm11,
        [EnumCssName(EnumCssType.Inbuilt, "offset-sm-12")]
        OffsetSm12,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-0")]
        OffsetMd0,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-1")]
        OffsetMd1,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-2")]
        OffsetMd2,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-3")]
        OffsetMd3,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-4")]
        OffsetMd4,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-5")]
        OffsetMd5,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-6")]
        OffsetMd6,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-7")]
        OffsetMd7,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-8")]
        OffsetMd8,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-9")]
        OffsetMd9,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-10")]
        OffsetMd10,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-11")]
        OffsetMd11,
        [EnumCssName(EnumCssType.Inbuilt, "offset-md-12")]
        OffsetMd12,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-0")]
        OffsetLg0,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-1")]
        OffsetLg1,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-2")]
        OffsetLg2,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-3")]
        OffsetLg3,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-4")]
        OffsetLg4,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-5")]
        OffsetLg5,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-6")]
        OffsetLg6,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-7")]
        OffsetLg7,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-8")]
        OffsetLg8,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-9")]
        OffsetLg9,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-10")]
        OffsetLg10,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-11")]
        OffsetLg11,
        [EnumCssName(EnumCssType.Inbuilt, "offset-lg-12")]
        OffsetLg12,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-0")]
        OffsetXl0,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-1")]
        OffsetXl1,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-2")]
        OffsetXl2,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-3")]
        OffsetXl3,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-4")]
        OffsetXl4,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-5")]
        OffsetXl5,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-6")]
        OffsetXl6,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-7")]
        OffsetXl7,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-8")]
        OffsetXl8,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-9")]
        OffsetXl9,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-10")]
        OffsetXl10,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-11")]
        OffsetXl11,
        [EnumCssName(EnumCssType.Inbuilt, "offset-xl-12")]
        OffsetXl12,


        [EnumCssName(EnumCssType.Inbuilt, "order-first")]
        OrderFirst,
        [EnumCssName(EnumCssType.Inbuilt, "order-0")]
        Order0,
        [EnumCssName(EnumCssType.Inbuilt, "order-1")]
        Order1,
        [EnumCssName(EnumCssType.Inbuilt, "order-2")]
        Order2,
        [EnumCssName(EnumCssType.Inbuilt, "order-3")]
        Order3,
        [EnumCssName(EnumCssType.Inbuilt, "order-4")]
        Order4,
        [EnumCssName(EnumCssType.Inbuilt, "order-5")]
        Order5,
        [EnumCssName(EnumCssType.Inbuilt, "order-6")]
        Order6,
        [EnumCssName(EnumCssType.Inbuilt, "order-7")]
        Order7,
        [EnumCssName(EnumCssType.Inbuilt, "order-8")]
        Order8,
        [EnumCssName(EnumCssType.Inbuilt, "order-9")]
        Order9,
        [EnumCssName(EnumCssType.Inbuilt, "order-10")]
        Order10,
        [EnumCssName(EnumCssType.Inbuilt, "order-11")]
        Order11,
        [EnumCssName(EnumCssType.Inbuilt, "order-12")]
        Order12,
        [EnumCssName(EnumCssType.Inbuilt, "order-last")]
        OrderLast,

        [EnumCssName(EnumCssType.Inbuilt, "g-0")]
        G0,
        [EnumCssName(EnumCssType.Inbuilt, "g-1")]
        G1,
        [EnumCssName(EnumCssType.Inbuilt, "g-2")]
        G2,
        [EnumCssName(EnumCssType.Inbuilt, "g-3")]
        G3,
        [EnumCssName(EnumCssType.Inbuilt, "g-4")]
        G4,
        [EnumCssName(EnumCssType.Inbuilt, "g-5")]
        G5,
        [EnumCssName(EnumCssType.Inbuilt, "gx-0")]
        GX0,
        [EnumCssName(EnumCssType.Inbuilt, "gx-1")]
        GX1,
        [EnumCssName(EnumCssType.Inbuilt, "gx-2")]
        GX2,
        [EnumCssName(EnumCssType.Inbuilt, "gx-3")]
        GX3,
        [EnumCssName(EnumCssType.Inbuilt, "gx-4")]
        GX4,
        [EnumCssName(EnumCssType.Inbuilt, "gx-5")]
        GX5,
        [EnumCssName(EnumCssType.Inbuilt, "gy-0")]
        GY0,
        [EnumCssName(EnumCssType.Inbuilt, "gy-1")]
        GY1,
        [EnumCssName(EnumCssType.Inbuilt, "gy-2")]
        GY2,
        [EnumCssName(EnumCssType.Inbuilt, "gy-3")]
        GY3,
        [EnumCssName(EnumCssType.Inbuilt, "gy-4")]
        GY4,
        [EnumCssName(EnumCssType.Inbuilt, "gy-5")]
        GY5,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row")]
        Row,

        [EnumCssName(EnumCssType.Inbuilt, "row-cols-auto")]
        RowColsAuto,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-1")]
        RowCols1,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-2")]
        RowCols2,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-3")]
        RowCols3,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-4")]
        RowCols4,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-5")]
        RowCols5,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-6")]
        RowCols6,

        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-auto")]
        RowColsMdAuto,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-1")]
        RowColsMd1,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-2")]
        RowColsMd2,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-3")]
        RowColsMd3,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-4")]
        RowColsMd4,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-5")]
        RowColsMd5,
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-md-6")]
        RowColsMd6
    }
}

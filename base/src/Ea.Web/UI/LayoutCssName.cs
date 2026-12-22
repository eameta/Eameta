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
        RowColsMd6,
        /// <summary>
        /// 等分列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl")]
        ColXxl,
        /// <summary>
        /// 列宽 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-1")]
        ColXxl1,
        /// <summary>
        /// 列宽 10（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-10")]
        ColXxl10,
        /// <summary>
        /// 列宽 11（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-11")]
        ColXxl11,
        /// <summary>
        /// 列宽 12（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-12")]
        ColXxl12,
        /// <summary>
        /// 列宽 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-2")]
        ColXxl2,
        /// <summary>
        /// 列宽 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-3")]
        ColXxl3,
        /// <summary>
        /// 列宽 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-4")]
        ColXxl4,
        /// <summary>
        /// 列宽 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-5")]
        ColXxl5,
        /// <summary>
        /// 列宽 6（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-6")]
        ColXxl6,
        /// <summary>
        /// 列宽 7（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-7")]
        ColXxl7,
        /// <summary>
        /// 列宽 8（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-8")]
        ColXxl8,
        /// <summary>
        /// 列宽 9（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-9")]
        ColXxl9,
        /// <summary>
        /// 列宽自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-xxl-auto")]
        ColXxlAuto,
        /// <summary>
        /// 列间距 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-0")]
        ColumnGap0,
        /// <summary>
        /// 列间距 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-1")]
        ColumnGap1,
        /// <summary>
        /// 列间距 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-2")]
        ColumnGap2,
        /// <summary>
        /// 列间距 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-3")]
        ColumnGap3,
        /// <summary>
        /// 列间距 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-4")]
        ColumnGap4,
        /// <summary>
        /// 列间距 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-5")]
        ColumnGap5,
        /// <summary>
        /// 列间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-0")]
        ColumnGapLg0,
        /// <summary>
        /// 列间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-1")]
        ColumnGapLg1,
        /// <summary>
        /// 列间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-2")]
        ColumnGapLg2,
        /// <summary>
        /// 列间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-3")]
        ColumnGapLg3,
        /// <summary>
        /// 列间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-4")]
        ColumnGapLg4,
        /// <summary>
        /// 列间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-lg-5")]
        ColumnGapLg5,
        /// <summary>
        /// 列间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-0")]
        ColumnGapMd0,
        /// <summary>
        /// 列间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-1")]
        ColumnGapMd1,
        /// <summary>
        /// 列间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-2")]
        ColumnGapMd2,
        /// <summary>
        /// 列间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-3")]
        ColumnGapMd3,
        /// <summary>
        /// 列间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-4")]
        ColumnGapMd4,
        /// <summary>
        /// 列间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-md-5")]
        ColumnGapMd5,
        /// <summary>
        /// 列间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-0")]
        ColumnGapSm0,
        /// <summary>
        /// 列间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-1")]
        ColumnGapSm1,
        /// <summary>
        /// 列间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-2")]
        ColumnGapSm2,
        /// <summary>
        /// 列间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-3")]
        ColumnGapSm3,
        /// <summary>
        /// 列间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-4")]
        ColumnGapSm4,
        /// <summary>
        /// 列间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-sm-5")]
        ColumnGapSm5,
        /// <summary>
        /// 列间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-0")]
        ColumnGapXl0,
        /// <summary>
        /// 列间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-1")]
        ColumnGapXl1,
        /// <summary>
        /// 列间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-2")]
        ColumnGapXl2,
        /// <summary>
        /// 列间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-3")]
        ColumnGapXl3,
        /// <summary>
        /// 列间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-4")]
        ColumnGapXl4,
        /// <summary>
        /// 列间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xl-5")]
        ColumnGapXl5,
        /// <summary>
        /// 列间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-0")]
        ColumnGapXxl0,
        /// <summary>
        /// 列间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-1")]
        ColumnGapXxl1,
        /// <summary>
        /// 列间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-2")]
        ColumnGapXxl2,
        /// <summary>
        /// 列间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-3")]
        ColumnGapXxl3,
        /// <summary>
        /// 列间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-4")]
        ColumnGapXxl4,
        /// <summary>
        /// 列间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "column-gap-xxl-5")]
        ColumnGapXxl5,
        /// <summary>
        /// 网格间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-0")]
        GLg0,
        /// <summary>
        /// 网格间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-1")]
        GLg1,
        /// <summary>
        /// 网格间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-2")]
        GLg2,
        /// <summary>
        /// 网格间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-3")]
        GLg3,
        /// <summary>
        /// 网格间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-4")]
        GLg4,
        /// <summary>
        /// 网格间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-lg-5")]
        GLg5,
        /// <summary>
        /// 网格间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-0")]
        GMd0,
        /// <summary>
        /// 网格间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-1")]
        GMd1,
        /// <summary>
        /// 网格间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-2")]
        GMd2,
        /// <summary>
        /// 网格间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-3")]
        GMd3,
        /// <summary>
        /// 网格间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-4")]
        GMd4,
        /// <summary>
        /// 网格间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-md-5")]
        GMd5,
        /// <summary>
        /// 网格间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-0")]
        GSm0,
        /// <summary>
        /// 网格间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-1")]
        GSm1,
        /// <summary>
        /// 网格间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-2")]
        GSm2,
        /// <summary>
        /// 网格间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-3")]
        GSm3,
        /// <summary>
        /// 网格间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-4")]
        GSm4,
        /// <summary>
        /// 网格间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-sm-5")]
        GSm5,
        /// <summary>
        /// 网格间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-0")]
        GXl0,
        /// <summary>
        /// 网格间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-1")]
        GXl1,
        /// <summary>
        /// 网格间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-2")]
        GXl2,
        /// <summary>
        /// 网格间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-3")]
        GXl3,
        /// <summary>
        /// 网格间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-4")]
        GXl4,
        /// <summary>
        /// 网格间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xl-5")]
        GXl5,
        /// <summary>
        /// 网格间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-0")]
        G_Xxl0,
        /// <summary>
        /// 网格间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-1")]
        G_Xxl1,
        /// <summary>
        /// 网格间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-2")]
        G_Xxl2,
        /// <summary>
        /// 网格间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-3")]
        G_Xxl3,
        /// <summary>
        /// 网格间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-4")]
        G_Xxl4,
        /// <summary>
        /// 网格间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "g-xxl-5")]
        G_Xxl5,
        /// <summary>
        /// 水平网格间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-0")]
        GXLg0,
        /// <summary>
        /// 水平网格间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-1")]
        GXLg1,
        /// <summary>
        /// 水平网格间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-2")]
        GXLg2,
        /// <summary>
        /// 水平网格间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-3")]
        GXLg3,
        /// <summary>
        /// 水平网格间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-4")]
        GXLg4,
        /// <summary>
        /// 水平网格间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-lg-5")]
        GXLg5,
        /// <summary>
        /// 水平网格间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-0")]
        GXMd0,
        /// <summary>
        /// 水平网格间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-1")]
        GXMd1,
        /// <summary>
        /// 水平网格间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-2")]
        GXMd2,
        /// <summary>
        /// 水平网格间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-3")]
        GXMd3,
        /// <summary>
        /// 水平网格间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-4")]
        GXMd4,
        /// <summary>
        /// 水平网格间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-md-5")]
        GXMd5,
        /// <summary>
        /// 水平网格间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-0")]
        GXSm0,
        /// <summary>
        /// 水平网格间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-1")]
        GXSm1,
        /// <summary>
        /// 水平网格间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-2")]
        GXSm2,
        /// <summary>
        /// 水平网格间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-3")]
        GXSm3,
        /// <summary>
        /// 水平网格间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-4")]
        GXSm4,
        /// <summary>
        /// 水平网格间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-sm-5")]
        GXSm5,
        /// <summary>
        /// 水平网格间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-0")]
        GXXl0,
        /// <summary>
        /// 水平网格间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-1")]
        GXXl1,
        /// <summary>
        /// 水平网格间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-2")]
        GXXl2,
        /// <summary>
        /// 水平网格间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-3")]
        GXXl3,
        /// <summary>
        /// 水平网格间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-4")]
        GXXl4,
        /// <summary>
        /// 水平网格间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xl-5")]
        GXXl5,
        /// <summary>
        /// 水平网格间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-0")]
        GXXxl0,
        /// <summary>
        /// 水平网格间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-1")]
        GXXxl1,
        /// <summary>
        /// 水平网格间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-2")]
        GXXxl2,
        /// <summary>
        /// 水平网格间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-3")]
        GXXxl3,
        /// <summary>
        /// 水平网格间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-4")]
        GXXxl4,
        /// <summary>
        /// 水平网格间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gx-xxl-5")]
        GXXxl5,
        /// <summary>
        /// 垂直网格间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-0")]
        GYLg0,
        /// <summary>
        /// 垂直网格间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-1")]
        GYLg1,
        /// <summary>
        /// 垂直网格间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-2")]
        GYLg2,
        /// <summary>
        /// 垂直网格间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-3")]
        GYLg3,
        /// <summary>
        /// 垂直网格间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-4")]
        GYLg4,
        /// <summary>
        /// 垂直网格间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-lg-5")]
        GYLg5,
        /// <summary>
        /// 垂直网格间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-0")]
        GYMd0,
        /// <summary>
        /// 垂直网格间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-1")]
        GYMd1,
        /// <summary>
        /// 垂直网格间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-2")]
        GYMd2,
        /// <summary>
        /// 垂直网格间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-3")]
        GYMd3,
        /// <summary>
        /// 垂直网格间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-4")]
        GYMd4,
        /// <summary>
        /// 垂直网格间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-md-5")]
        GYMd5,
        /// <summary>
        /// 垂直网格间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-0")]
        GYSm0,
        /// <summary>
        /// 垂直网格间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-1")]
        GYSm1,
        /// <summary>
        /// 垂直网格间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-2")]
        GYSm2,
        /// <summary>
        /// 垂直网格间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-3")]
        GYSm3,
        /// <summary>
        /// 垂直网格间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-4")]
        GYSm4,
        /// <summary>
        /// 垂直网格间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-sm-5")]
        GYSm5,
        /// <summary>
        /// 垂直网格间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-0")]
        GYXl0,
        /// <summary>
        /// 垂直网格间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-1")]
        GYXl1,
        /// <summary>
        /// 垂直网格间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-2")]
        GYXl2,
        /// <summary>
        /// 垂直网格间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-3")]
        GYXl3,
        /// <summary>
        /// 垂直网格间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-4")]
        GYXl4,
        /// <summary>
        /// 垂直网格间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xl-5")]
        GYXl5,
        /// <summary>
        /// 垂直网格间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-0")]
        GYXxl0,
        /// <summary>
        /// 垂直网格间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-1")]
        GYXxl1,
        /// <summary>
        /// 垂直网格间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-2")]
        GYXxl2,
        /// <summary>
        /// 垂直网格间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-3")]
        GYXxl3,
        /// <summary>
        /// 垂直网格间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-4")]
        GYXxl4,
        /// <summary>
        /// 垂直网格间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "gy-xxl-5")]
        GYXxl5,
        /// <summary>
        /// 偏移 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-0")]
        OffsetXxl0,
        /// <summary>
        /// 偏移 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-1")]
        OffsetXxl1,
        /// <summary>
        /// 偏移 10（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-10")]
        OffsetXxl10,
        /// <summary>
        /// 偏移 11（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-11")]
        OffsetXxl11,
        /// <summary>
        /// 偏移 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-2")]
        OffsetXxl2,
        /// <summary>
        /// 偏移 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-3")]
        OffsetXxl3,
        /// <summary>
        /// 偏移 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-4")]
        OffsetXxl4,
        /// <summary>
        /// 偏移 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-5")]
        OffsetXxl5,
        /// <summary>
        /// 偏移 6（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-6")]
        OffsetXxl6,
        /// <summary>
        /// 偏移 7（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-7")]
        OffsetXxl7,
        /// <summary>
        /// 偏移 8（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-8")]
        OffsetXxl8,
        /// <summary>
        /// 偏移 9（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offset-xxl-9")]
        OffsetXxl9,
        /// <summary>
        /// 排序 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-0")]
        OrderLg0,
        /// <summary>
        /// 排序 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-1")]
        OrderLg1,
        /// <summary>
        /// 排序 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-2")]
        OrderLg2,
        /// <summary>
        /// 排序 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-3")]
        OrderLg3,
        /// <summary>
        /// 排序 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-4")]
        OrderLg4,
        /// <summary>
        /// 排序 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-5")]
        OrderLg5,
        /// <summary>
        /// 排序最前（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-first")]
        OrderLgFirst,
        /// <summary>
        /// 排序最后（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-lg-last")]
        OrderLgLast,
        /// <summary>
        /// 排序 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-0")]
        OrderMd0,
        /// <summary>
        /// 排序 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-1")]
        OrderMd1,
        /// <summary>
        /// 排序 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-2")]
        OrderMd2,
        /// <summary>
        /// 排序 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-3")]
        OrderMd3,
        /// <summary>
        /// 排序 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-4")]
        OrderMd4,
        /// <summary>
        /// 排序 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-5")]
        OrderMd5,
        /// <summary>
        /// 排序最前（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-first")]
        OrderMdFirst,
        /// <summary>
        /// 排序最后（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-md-last")]
        OrderMdLast,
        /// <summary>
        /// 排序 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-0")]
        OrderSm0,
        /// <summary>
        /// 排序 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-1")]
        OrderSm1,
        /// <summary>
        /// 排序 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-2")]
        OrderSm2,
        /// <summary>
        /// 排序 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-3")]
        OrderSm3,
        /// <summary>
        /// 排序 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-4")]
        OrderSm4,
        /// <summary>
        /// 排序 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-5")]
        OrderSm5,
        /// <summary>
        /// 排序最前（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-first")]
        OrderSmFirst,
        /// <summary>
        /// 排序最后（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-sm-last")]
        OrderSmLast,
        /// <summary>
        /// 排序 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-0")]
        OrderXl0,
        /// <summary>
        /// 排序 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-1")]
        OrderXl1,
        /// <summary>
        /// 排序 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-2")]
        OrderXl2,
        /// <summary>
        /// 排序 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-3")]
        OrderXl3,
        /// <summary>
        /// 排序 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-4")]
        OrderXl4,
        /// <summary>
        /// 排序 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-5")]
        OrderXl5,
        /// <summary>
        /// 排序最前（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-first")]
        OrderXlFirst,
        /// <summary>
        /// 排序最后（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xl-last")]
        OrderXlLast,
        /// <summary>
        /// 排序 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-0")]
        OrderXxl0,
        /// <summary>
        /// 排序 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-1")]
        OrderXxl1,
        /// <summary>
        /// 排序 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-2")]
        OrderXxl2,
        /// <summary>
        /// 排序 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-3")]
        OrderXxl3,
        /// <summary>
        /// 排序 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-4")]
        OrderXxl4,
        /// <summary>
        /// 排序 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-5")]
        OrderXxl5,
        /// <summary>
        /// 排序最前（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-first")]
        OrderXxlFirst,
        /// <summary>
        /// 排序最后（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "order-xxl-last")]
        OrderXxlLast,
        /// <summary>
        /// 每行 1 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-1")]
        RowColsLg1,
        /// <summary>
        /// 每行 2 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-2")]
        RowColsLg2,
        /// <summary>
        /// 每行 3 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-3")]
        RowColsLg3,
        /// <summary>
        /// 每行 4 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-4")]
        RowColsLg4,
        /// <summary>
        /// 每行 5 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-5")]
        RowColsLg5,
        /// <summary>
        /// 每行 6 列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-6")]
        RowColsLg6,
        /// <summary>
        /// 每行自动列（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-lg-auto")]
        RowColsLgAuto,
        /// <summary>
        /// 每行 1 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-1")]
        RowColsSm1,
        /// <summary>
        /// 每行 2 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-2")]
        RowColsSm2,
        /// <summary>
        /// 每行 3 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-3")]
        RowColsSm3,
        /// <summary>
        /// 每行 4 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-4")]
        RowColsSm4,
        /// <summary>
        /// 每行 5 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-5")]
        RowColsSm5,
        /// <summary>
        /// 每行 6 列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-6")]
        RowColsSm6,
        /// <summary>
        /// 每行自动列（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-sm-auto")]
        RowColsSmAuto,
        /// <summary>
        /// 每行 1 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-1")]
        RowColsXl1,
        /// <summary>
        /// 每行 2 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-2")]
        RowColsXl2,
        /// <summary>
        /// 每行 3 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-3")]
        RowColsXl3,
        /// <summary>
        /// 每行 4 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-4")]
        RowColsXl4,
        /// <summary>
        /// 每行 5 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-5")]
        RowColsXl5,
        /// <summary>
        /// 每行 6 列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-6")]
        RowColsXl6,
        /// <summary>
        /// 每行自动列（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xl-auto")]
        RowColsXlAuto,
        /// <summary>
        /// 每行 1 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-1")]
        RowColsXxl1,
        /// <summary>
        /// 每行 2 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-2")]
        RowColsXxl2,
        /// <summary>
        /// 每行 3 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-3")]
        RowColsXxl3,
        /// <summary>
        /// 每行 4 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-4")]
        RowColsXxl4,
        /// <summary>
        /// 每行 5 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-5")]
        RowColsXxl5,
        /// <summary>
        /// 每行 6 列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-6")]
        RowColsXxl6,
        /// <summary>
        /// 每行自动列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-cols-xxl-auto")]
        RowColsXxlAuto,
        /// <summary>
        /// 行间距 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-0")]
        RowGap0,
        /// <summary>
        /// 行间距 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-1")]
        RowGap1,
        /// <summary>
        /// 行间距 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-2")]
        RowGap2,
        /// <summary>
        /// 行间距 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-3")]
        RowGap3,
        /// <summary>
        /// 行间距 4
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-4")]
        RowGap4,
        /// <summary>
        /// 行间距 5
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-5")]
        RowGap5,
        /// <summary>
        /// 行间距 0（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-0")]
        RowGapLg0,
        /// <summary>
        /// 行间距 1（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-1")]
        RowGapLg1,
        /// <summary>
        /// 行间距 2（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-2")]
        RowGapLg2,
        /// <summary>
        /// 行间距 3（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-3")]
        RowGapLg3,
        /// <summary>
        /// 行间距 4（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-4")]
        RowGapLg4,
        /// <summary>
        /// 行间距 5（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-lg-5")]
        RowGapLg5,
        /// <summary>
        /// 行间距 0（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-0")]
        RowGapMd0,
        /// <summary>
        /// 行间距 1（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-1")]
        RowGapMd1,
        /// <summary>
        /// 行间距 2（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-2")]
        RowGapMd2,
        /// <summary>
        /// 行间距 3（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-3")]
        RowGapMd3,
        /// <summary>
        /// 行间距 4（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-4")]
        RowGapMd4,
        /// <summary>
        /// 行间距 5（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-md-5")]
        RowGapMd5,
        /// <summary>
        /// 行间距 0（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-0")]
        RowGapSm0,
        /// <summary>
        /// 行间距 1（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-1")]
        RowGapSm1,
        /// <summary>
        /// 行间距 2（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-2")]
        RowGapSm2,
        /// <summary>
        /// 行间距 3（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-3")]
        RowGapSm3,
        /// <summary>
        /// 行间距 4（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-4")]
        RowGapSm4,
        /// <summary>
        /// 行间距 5（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-sm-5")]
        RowGapSm5,
        /// <summary>
        /// 行间距 0（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-0")]
        RowGapXl0,
        /// <summary>
        /// 行间距 1（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-1")]
        RowGapXl1,
        /// <summary>
        /// 行间距 2（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-2")]
        RowGapXl2,
        /// <summary>
        /// 行间距 3（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-3")]
        RowGapXl3,
        /// <summary>
        /// 行间距 4（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-4")]
        RowGapXl4,
        /// <summary>
        /// 行间距 5（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xl-5")]
        RowGapXl5,
        /// <summary>
        /// 行间距 0（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-0")]
        RowGapXxl0,
        /// <summary>
        /// 行间距 1（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-1")]
        RowGapXxl1,
        /// <summary>
        /// 行间距 2（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-2")]
        RowGapXxl2,
        /// <summary>
        /// 行间距 3（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-3")]
        RowGapXxl3,
        /// <summary>
        /// 行间距 4（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-4")]
        RowGapXxl4,
        /// <summary>
        /// 行间距 5（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "row-gap-xxl-5")]
        RowGapXxl5
    }
}

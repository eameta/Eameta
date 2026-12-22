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
    [GuidAttribute("c0d77403-9761-4103-8624-36a16c77081c")] //0374d7c061970341862436a16c77081c
    public enum TableCssName
    {
        /// <summary>
        /// 一级表
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Meta, "0374d7c098f08c49bd0d12ffa10e43ab", FixedName = "ea-table-first")]
        First,
        /// <summary>
        /// 二级表
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Meta, "0374d7c0bfe02d49bdd140f02581b70f", FixedName = "ea-table-second")]
        Second,
        /// <summary>
        /// 动态表格
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Meta, "0374d7c0e7ee284e92ac35e7bff767e6", FixedName = "ea-table-dynamic")]
        DynamicTable,
        /// <summary>
        /// 分组报表
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Meta, "03805ac072ec5c42896dab7f5d37a433", FixedName = "ea-table-groupby")]
        GroupBy,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssName(EnumCssType.Inbuilt, "ea-groupby-subtotal")]
        GroupBySubtotal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssName(EnumCssType.Inbuilt, "ea-groupby-total")]
        GroupByTotal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "ea-groupby-subtotal-title")]
        GroupBySubtotalTitle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "ea-groupby-total-title")]
        GroupByTotalTitle,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table")]
        Table,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-bordered")]
        TableBordered,
        /// <summary>
        /// 无边框
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-borderless")]
        TableBorderless,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-striped")]
        TableStripe,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-dark")]
        TableDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-hover")]
        TableHover,
        /// <summary>
        /// 树形表（扩展）
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-tree")]
        TableTree,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssName(EnumCssType.Inbuilt, "table-sm")]
        TableSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-active")]
        TableActive,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-primary")]
        TablePrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-secondary")]
        TableSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-success")]
        TableSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-warning")]
        TableWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-info")]
        TableInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-danger")]
        TableDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Table)]
        [EnumCssTarget(HtmlTag.Tr)]
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "table-light")]
        TableLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive")]
        TableResponsive,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive-sm")]
        TableResponsiveSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive-md")]
        TableResponsiveMd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive-lg")]
        TableResponsiveLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive-xl")]
        TableResponsiveXl,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "row-counter")]
        RowCounter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "row-checkbox")]
        RowCheckbox,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Td)]
        [EnumCssName(EnumCssType.Inbuilt, "row-radio")]
        RowRadio,
        /// <summary>
        /// 表格标题在顶部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "caption-top")]
        CaptionTop,
        /// <summary>
        /// 表格分组分隔线
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "table-group-divider")]
        TableGroupDivider,
        /// <summary>
        /// 表格响应式（xxl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "table-responsive-xxl")]
        TableResponsiveXxl,
        /// <summary>
        /// 表格列条纹
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "table-striped-columns")]
        TableStripedColumns
    }
}

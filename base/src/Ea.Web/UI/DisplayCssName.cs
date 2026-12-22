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
    [GuidAttribute("a4d77403-8144-4a8b-b2bf-9751a8e61097")] //0374d7a444818b4ab2bf9751a8e61097
    public enum DisplayCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-none")]
        DNone,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-inline")]
        DInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-inline-block")]
        DInlineBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-block")]
        DBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-grid")]
        DGrid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-table")]
        DTable,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-table-cell")]
        DTableCell,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-table-row")]
        DTableRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-flex")]
        DFlex,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-inline-flex")]
        DInlineFlex,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-none")]
        DSmNone,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-inline")]
        DSmInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-inline-block")]
        DSmInlineBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-block")]
        DSmBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-grid")]
        DSmGrid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-table")]
        DSmTable,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-table-cell")]
        DSmTableCell,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-table-row")]
        DSmTableRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-flex")]
        DSmFlex,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-inline-flex")]
        DSmInlineFlex,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-none")]
        DMdNone,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-inline")]
        DMdInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-inline-block")]
        DMdInlineBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-block")]
        DMdBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-grid")]
        DMdGrid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-table")]
        DMdTable,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-table-cell")]
        DMdTableCell,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-table-row")]
        DMdTableRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-flex")]
        DMdFlex,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-inline-flex")]
        DMdInlineFlex,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-none")]
        DLgNone,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-inline")]
        DLgInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-inline-block")]
        DLgInlineBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-block")]
        DLgBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-grid")]
        DLgGrid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-table")]
        DLgTable,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-table-cell")]
        DLgTableCell,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-table-row")]
        DLgTableRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-flex")]
        DLgFlex,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-inline-flex")]
        DLgInlineFlex,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-none")]
        DXlNone,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-inline")]
        DXlInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-inline-block")]
        DXlInlineBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-block")]
        DXlBlock,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-grid")]
        DXlGrid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-table")]
        DXlTable,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-table-cell")]
        DXlTableCell,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-table-row")]
        DXlTableRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-flex")]
        DXlFlex,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-inline-flex")]
        DXlInlineFlex,
        /// <summary>
        /// 显示-行内网格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-inline-grid")]
        DInlineGrid,
        /// <summary>
        /// 显示-行内网格（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-lg-inline-grid")]
        DLgInlineGrid,
        /// <summary>
        /// 显示-行内网格（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-md-inline-grid")]
        DMdInlineGrid,
        /// <summary>
        /// 打印时显示-块
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-block")]
        DPrintBlock,
        /// <summary>
        /// 打印时显示-弹性
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-flex")]
        DPrintFlex,
        /// <summary>
        /// 打印时显示-网格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-grid")]
        DPrintGrid,
        /// <summary>
        /// 打印时显示-行内
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-inline")]
        DPrintInline,
        /// <summary>
        /// 打印时显示-行内块
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-inline-block")]
        DPrintInlineBlock,
        /// <summary>
        /// 打印时显示-行内弹性
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-inline-flex")]
        DPrintInlineFlex,
        /// <summary>
        /// 打印时显示-行内网格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-inline-grid")]
        DPrintInlineGrid,
        /// <summary>
        /// 打印时显示-隐藏
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-none")]
        DPrintNone,
        /// <summary>
        /// 打印时显示-表格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-table")]
        DPrintTable,
        /// <summary>
        /// 打印时显示-表格单元格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-table-cell")]
        DPrintTableCell,
        /// <summary>
        /// 打印时显示-表格行
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-print-table-row")]
        DPrintTableRow,
        /// <summary>
        /// 显示-行内网格（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-sm-inline-grid")]
        DSmInlineGrid,
        /// <summary>
        /// 显示-行内网格（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xl-inline-grid")]
        DXlInlineGrid,
        /// <summary>
        /// 显示-块（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-block")]
        DXxlBlock,
        /// <summary>
        /// 显示-弹性（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-flex")]
        DXxlFlex,
        /// <summary>
        /// 显示-网格（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-grid")]
        DXxlGrid,
        /// <summary>
        /// 显示-行内（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-inline")]
        DXxlInline,
        /// <summary>
        /// 显示-行内块（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-inline-block")]
        DXxlInlineBlock,
        /// <summary>
        /// 显示-行内弹性（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-inline-flex")]
        DXxlInlineFlex,
        /// <summary>
        /// 显示-行内网格（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-inline-grid")]
        DXxlInlineGrid,
        /// <summary>
        /// 显示-隐藏（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-none")]
        DXxlNone,
        /// <summary>
        /// 显示-表格（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-table")]
        DXxlTable,
        /// <summary>
        /// 显示-表格单元格（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-table-cell")]
        DXxlTableCell,
        /// <summary>
        /// 显示-表格行（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "d-xxl-table-row")]
        DXxlTableRow
    }
}

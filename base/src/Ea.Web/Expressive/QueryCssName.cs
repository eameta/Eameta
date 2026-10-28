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
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(HtmlTag.P)]
    [EnumCssTarget(HtmlTag.Div)]
    [Guid("bcd77403-c23d-4376-9353-20e1c61414a8")] //0374d7bc3dc27643935320e1c61414a8
    public enum QueryCssName
    {
        /// <summary>
        /// 查询面板
        /// </summary>
        [EnumCssTarget(typeof(NormalQueryPanel))]
        [EnumCssName(EnumCssType.Meta, "0374d7ee457b7e479158663a05a4eba6", FixedName = "query")]
        Query,
        /// <summary>
        /// 查询面板吸顶
        /// </summary>
        [EnumCssTarget(typeof(NormalQueryPanel))]
        [EnumCssName(EnumCssType.Meta, "0374d7ee64e9384bbbb1b046c0099825", FixedName = "query-ceiling")]
        QueryCeiling,
        /// <summary>
        /// 查询条件显示面板
        /// </summary>
        [EnumCssTarget(typeof(QueryConditionsView))]
        [EnumCssName(EnumCssType.Meta, "0374d70ba330dd4f92c26a91ee7e4d8f", FixedName = "query-conditions")]
        QueryConditions,
        /// <summary>
        /// 快捷查询区
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-simple")]
        QuerySimple,
        /// <summary>
        /// 高级查询区
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-full")]
        QueryFull,
        /// <summary>
        /// 查询面板中的查询项（包括标题和查询控件）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-item")]
        QueryItem,
        /// <summary>
        /// 查询面板中的更多查询项
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-item-more")]
        QueryItemMore,
        /// <summary>
        /// 查询面板中的查询项标题
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-label")]
        QueryLabel,
        /// <summary>
        /// 查询面板中的查询项内容
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-body")]
        QueryBody,
        /// <summary>
        /// 查询面板中的按钮区
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-btns")]
        QueryButtons,
        /// <summary>
        /// 查询面板中的提交按钮
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-btn-post")]
        QueryButtonPost,
        /// <summary>
        /// 查询面板中的重置按钮
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-btn-reset")]
        QueryButtonReset,
        /// <summary>
        /// 查询面板中的更多/收起
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "query-btn-more")]
        QueryButtonMore
    }
}

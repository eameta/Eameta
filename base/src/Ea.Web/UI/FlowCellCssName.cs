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
    [EnumCssTarget(typeof(FlowCell))]
    [EnumCssGroup]
    [GuidAttribute("09e67003-4cf2-43c8-a323-c7d12e12d48d")] //0370e609f24cc843a323c7d12e12d48d
    public enum FlowCellCssName
    {
        /// <summary>
        /// 标题格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-title")]
        Title,
        /// <summary>
        /// 与标题格配合使用（顶对齐）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-title-top")]
        TitleTop,
        /// <summary>
        /// 标题格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-group")]
        Group,
        /// <summary>
        /// 内容格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-content")]
        Content
    }
}

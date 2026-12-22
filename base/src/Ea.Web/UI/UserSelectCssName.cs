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
    /// 文本选择
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("d7c9ebb0-2200-506a-854f-707180075c7f")] //b0ebc9d700226a50854f707180075c7f
    public enum UserSelectCssName
    {
        /// <summary>
        /// 文本选择-全部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "user-select-all")]
        UserSelectAll,
        /// <summary>
        /// 文本选择-自动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "user-select-auto")]
        UserSelectAuto,
        /// <summary>
        /// 文本选择-禁止
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "user-select-none")]
        UserSelectNone
    }
}

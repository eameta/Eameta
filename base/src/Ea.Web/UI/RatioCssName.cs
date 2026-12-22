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
    /// 比例
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("f43e35db-86eb-52ba-840b-0d7d496cd53e")] //db353ef4eb86ba52840b0d7d496cd53e
    public enum RatioCssName
    {
        /// <summary>
        /// 比例容器
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ratio")]
        Ratio,
        /// <summary>
        /// 比例 16:9
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ratio-16x9")]
        Ratio16x9,
        /// <summary>
        /// 比例 1:1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ratio-1x1")]
        Ratio1x1,
        /// <summary>
        /// 比例 21:9
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ratio-21x9")]
        Ratio21x9,
        /// <summary>
        /// 比例 4:3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "ratio-4x3")]
        Ratio4x3
    }
}

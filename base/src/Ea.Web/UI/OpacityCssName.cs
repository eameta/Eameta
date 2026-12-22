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
    /// 不透明度
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("aa1487f5-151a-55b3-aa5a-e3f272021f8a")] //f58714aa1a15b355aa5ae3f272021f8a
    public enum OpacityCssName
    {
        /// <summary>
        /// 不透明度 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "opacity-0")]
        Opacity0,
        /// <summary>
        /// 不透明度 100
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "opacity-100")]
        Opacity100,
        /// <summary>
        /// 不透明度 25
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "opacity-25")]
        Opacity25,
        /// <summary>
        /// 不透明度 50
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "opacity-50")]
        Opacity50,
        /// <summary>
        /// 不透明度 75
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "opacity-75")]
        Opacity75
    }
}

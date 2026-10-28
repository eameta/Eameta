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

using System.Runtime.InteropServices;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(HtmlI))]
    [EnumCssGroup]
    [GuidAttribute("b4d77403-5f1c-453e-b0a5-010fe7e5cf8c")] //0374d7b41c5f3e45b0a5010fe7e5cf8c
    public enum IconCssName
    {
        [EnumCssName(EnumCssType.Inbuilt, "icon")]
        Icon,
        [EnumCssName(EnumCssType.Inbuilt, "icon-sm")]
        IconSm,
        [EnumCssName(EnumCssType.Inbuilt, "icon-20")]
        Icon20,
        [EnumCssName(EnumCssType.Inbuilt, "icon-24")]
        Icon24,
        [EnumCssName(EnumCssType.Inbuilt, "icon-32")]
        Icon32,
        [EnumCssName(EnumCssType.Inbuilt, "icon-64")]
        Icon64,
        [EnumCssName(EnumCssType.Inbuilt, "icon-96")]
        Icon96,
        [EnumCssName(EnumCssType.Inbuilt, "icon-128")]
        Icon128,
        [EnumCssName(EnumCssType.Inbuilt, "icon-auto")]
        IconAuto,
        [EnumCssName(EnumCssType.Inbuilt, "icon-lg")]
        IconLg
    }
}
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
    [GuidAttribute("a6d77403-6837-4286-b8b5-52278d4db3f6")] //0374d7a637688642b8b552278d4db3f6
    public enum FloatCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-start")]
        FloatStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-end")]
        FloatEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-none")]
        FloatNone,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-sm-none")]
        FloatSmNone,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-md-none")]
        FloatMdNone,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-lg-none")]
        FloatLgNone,



        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xl-none")]
        FloatXlNone,
        /// <summary>
        /// 浮动-结束（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-lg-end")]
        FloatLgEnd,
        /// <summary>
        /// 浮动-起始（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-lg-start")]
        FloatLgStart,
        /// <summary>
        /// 浮动-结束（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-md-end")]
        FloatMdEnd,
        /// <summary>
        /// 浮动-起始（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-md-start")]
        FloatMdStart,
        /// <summary>
        /// 浮动-结束（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-sm-end")]
        FloatSmEnd,
        /// <summary>
        /// 浮动-起始（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-sm-start")]
        FloatSmStart,
        /// <summary>
        /// 浮动-结束（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xl-end")]
        FloatXlEnd,
        /// <summary>
        /// 浮动-起始（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xl-start")]
        FloatXlStart,
        /// <summary>
        /// 浮动-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xxl-end")]
        FloatXxlEnd,
        /// <summary>
        /// 浮动-不浮动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xxl-none")]
        FloatXxlNone,
        /// <summary>
        /// 浮动-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "float-xxl-start")]
        FloatXxlStart
    }
}

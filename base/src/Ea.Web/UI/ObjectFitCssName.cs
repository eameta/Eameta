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
    /// 对象适配
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("c4f2d995-2551-526c-9f1a-b83f794d7aaa")] //95d9f2c451256c529f1ab83f794d7aaa
    public enum ObjectFitCssName
    {
        /// <summary>
        /// 对象适配-包含
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-contain")]
        ObjectFitContain,
        /// <summary>
        /// 对象适配-覆盖
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-cover")]
        ObjectFitCover,
        /// <summary>
        /// 对象适配-拉伸填充
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-fill")]
        ObjectFitFill,
        /// <summary>
        /// 对象适配-包含（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-lg-contain")]
        ObjectFitLgContain,
        /// <summary>
        /// 对象适配-覆盖（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-lg-cover")]
        ObjectFitLgCover,
        /// <summary>
        /// 对象适配-拉伸填充（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-lg-fill")]
        ObjectFitLgFill,
        /// <summary>
        /// 对象适配-原始尺寸（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-lg-none")]
        ObjectFitLgNone,
        /// <summary>
        /// 对象适配-缩放（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-lg-scale")]
        ObjectFitLgScale,
        /// <summary>
        /// 对象适配-包含（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-md-contain")]
        ObjectFitMdContain,
        /// <summary>
        /// 对象适配-覆盖（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-md-cover")]
        ObjectFitMdCover,
        /// <summary>
        /// 对象适配-拉伸填充（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-md-fill")]
        ObjectFitMdFill,
        /// <summary>
        /// 对象适配-原始尺寸（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-md-none")]
        ObjectFitMdNone,
        /// <summary>
        /// 对象适配-缩放（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-md-scale")]
        ObjectFitMdScale,
        /// <summary>
        /// 对象适配-原始尺寸
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-none")]
        ObjectFitNone,
        /// <summary>
        /// 对象适配-缩放
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-scale")]
        ObjectFitScale,
        /// <summary>
        /// 对象适配-包含（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-sm-contain")]
        ObjectFitSmContain,
        /// <summary>
        /// 对象适配-覆盖（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-sm-cover")]
        ObjectFitSmCover,
        /// <summary>
        /// 对象适配-拉伸填充（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-sm-fill")]
        ObjectFitSmFill,
        /// <summary>
        /// 对象适配-原始尺寸（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-sm-none")]
        ObjectFitSmNone,
        /// <summary>
        /// 对象适配-缩放（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-sm-scale")]
        ObjectFitSmScale,
        /// <summary>
        /// 对象适配-包含（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xl-contain")]
        ObjectFitXlContain,
        /// <summary>
        /// 对象适配-覆盖（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xl-cover")]
        ObjectFitXlCover,
        /// <summary>
        /// 对象适配-拉伸填充（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xl-fill")]
        ObjectFitXlFill,
        /// <summary>
        /// 对象适配-原始尺寸（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xl-none")]
        ObjectFitXlNone,
        /// <summary>
        /// 对象适配-缩放（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xl-scale")]
        ObjectFitXlScale,
        /// <summary>
        /// 对象适配-包含（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xxl-contain")]
        ObjectFitXxlContain,
        /// <summary>
        /// 对象适配-覆盖（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xxl-cover")]
        ObjectFitXxlCover,
        /// <summary>
        /// 对象适配-拉伸填充（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xxl-fill")]
        ObjectFitXxlFill,
        /// <summary>
        /// 对象适配-原始尺寸（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xxl-none")]
        ObjectFitXxlNone,
        /// <summary>
        /// 对象适配-缩放（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "object-fit-xxl-scale")]
        ObjectFitXxlScale
    }
}

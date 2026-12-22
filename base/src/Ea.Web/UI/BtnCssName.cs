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
    [EnumCssTarget(HtmlTag.Button)]
    [EnumCssTarget(HtmlTag.A)]
    [EnumCssTarget(HtmlTag.Label)]
    [EnumCssGroup]
    [GuidAttribute("d2d57403-826c-4683-8135-94a635ee91c6")] //0374d5d26c828346813594a635ee91c6
    public enum BtnCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn")]
        Btn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssName(EnumCssType.Inbuilt, "btn-check")]
        BtnCheck,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-lg")]
        BtnLarge,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-sm")]
        BtnSmall,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-mini")]
        BtnMini,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-micro")]
        BtnMicro,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-primary")]
        BtnPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-secondary")]
        BtnSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-success")]
        BtnSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-danger")]
        BtnDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-warning")]
        BtnWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-info")]
        BtnInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-light")]
        BtnLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-dark")]
        BtnDark,
        /// <summary>
        /// 与form-control配合使用的按钮
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-form-control")]
        BtnFormControl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-primary")]
        BtnOutlinePrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-secondary")]
        BtnOutlineSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-success")]
        BtnOutlineSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-danger")]
        BtnOutlineDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-warning")]
        BtnOutlineWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-info")]
        BtnOutlineInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-light")]
        BtnOutlineLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-outline-dark")]
        BtnOutlineDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-inline")]
        BtnInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-link")]
        BtnLink,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-close")]
        BtnClose,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-close-white")]
        BtnCloseWhite,

        /// <summary>
        /// 页头路径栈回退按钮
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0397be77cbc5de47b5e4c01b273084cf", FixedName = "ea-btn-back")] // 77be9703-c5cb-47de-b5e4-c01b273084cf
        BtnBack,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039da3445ffa8841bda19cb31772dc72", FixedName = "ea-btn-config")] // 44a39d03-fa5f-4188-bda1-9cb31772dc72
        BtnConfig,
        /// <summary>
        /// 页头重载按钮
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039ba058014d744da113298c24a14ad5", FixedName = "ea-btn-reload")] // 58a09b03-4d01-4d74-a113-298c24a14ad5
        BtnReload,

        /// <summary>
        /// 弹出页多选清空按钮
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "03a4b41ca7223e46a3e7f97a72dae2e8", FixedName = "ea-btn-modal-multi-select")] // 1cb4a403-22a7-463e-a3e7-f97a72dae2e8
        BtnModalMultiSelectClear,

        /// <summary>
        /// 弹出页关闭按钮
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "03a4b41e7d29454fa0c3c9d634cd007b", FixedName = "ea-btn-modal-close")] // 1eb4a403-297d-4f45-a0c3-c9d634cd007b
        BtnModalClose
    }
}

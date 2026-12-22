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
    [GuidAttribute("a6d77403-34f4-44e6-a8ee-5f676a68eded")] //0374d7a6f434e644a8ee5f676a68eded
    public enum FormCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-floating")]
        FormFloating,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Label)]
        [EnumCssName(EnumCssType.Inbuilt, "col-form-label")]
        ColFormLabel,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-check")]
        FormCheck,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-check-inline")]
        FormCheckInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Label)]
        [EnumCssName(EnumCssType.Inbuilt, "form-check-label")]
        FormCheckLabel,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-check-input")]
        FormCheckInput,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-switch")]
        FormSwitch,
        /// <summary>
        /// 前后两个标签的开关
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-switch-2label")]
        FormSwitch2Label,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "form-select")]
        FormSelect,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-select-lg")]
        FormSelectLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-select-sm")]
        FormSelectSm,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Meta, "03a4d876671a774783f27c6a251fc408", FixedName = "ea-form-select-inline")]
        FormSelectInline,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "has-validation")]
        HasValidation,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "valid-feedback")]
        ValidFeedback,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "invalid-feedback")]
        InvalidFeedback,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "valid-tooltip")]
        ValidTooltip,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "invalid-tooltip")]
        InvalidTooltip,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "is-valid")]
        IsValid,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "is-invalid")]
        IsInvalid,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-control")]
        FormControl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-control-lg")]
        FormControlLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-control-sm")]
        FormControlSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-control-plaintext")]
        FormControlPlainText,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-text")]
        FormText,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssTarget(HtmlTag.Select)]
        [EnumCssName(EnumCssType.Inbuilt, "form-range")]
        FormRange,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssName(EnumCssType.Inbuilt, "form-daterange")]
        FormDateRange,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssName(EnumCssType.Inbuilt, "form-datetimerange")]
        FormDateTimeRange,



        /// <summary>
        /// 引用表输入框
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssName(EnumCssType.Meta, "03a387f5082d2f418d675ba6f0a886aa", FixedName = "ea-cite-input")]
        CiteInput,
        /// <summary>
        /// 引用表输入框（空）
        /// </summary>
        [EnumCssTarget(HtmlTag.Input)]
        [EnumCssName(EnumCssType.Meta, "03a32709fd23544fb5703ec851c97bea", FixedName = "ea-cite-null")]
        CiteNull,
        /// <summary>
        /// 引用表输入框（选项表格式）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "03a326fee6b85e4fba9e953971ae42e4", FixedName = "ea-cite-table")]
        CiteTable,
        /// <summary>
        /// 引用表下拉选择框（实际是在下拉层上的样式）
        /// </summary>
        //[EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "03a326fee6b85e4fba9e953971ae42e3", FixedName = "ea-cite-dropdown")] 
        CiteDropdown,

        /// <summary>
        /// 用于组合字段标题和字段内容
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "03a46af8840f7e4fb313528e4b9e4b4f", FixedName = "ea-form-group")]
        FormGroup,

        /// <summary>
        /// 用于标题内容组合面板
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "03a46b0fb03d69418a56bd312b97c991", FixedName = "ea-form-panel")]
        FormPanel,

        /// <summary>
        /// 表单
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "03a46b0f581bb64ea21f170c31afc0ee", FixedName = "ea-sheet")]
        Sheet,


        /// <summary>
        /// 任意标签（用于非表单情况下的标签文字）
        /// </summary>
        [EnumCssTarget(HtmlTag.Label)]
        [EnumCssName(EnumCssType.Meta, "03a48ee983d5e04f90d2b90d733dbce0", FixedName = "ea-any-label")]
        AnyLabel,

        /// <summary>
        /// 表单标签（大）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-form-label-lg")]
        ColFormLabelLg,
        /// <summary>
        /// 表单标签（小）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "col-form-label-sm")]
        ColFormLabelSm,
        /// <summary>
        /// 反向复选
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "form-check-reverse")]
        FormCheckReverse,
        /// <summary>
        /// 颜色控件
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "form-control-color")]
        FormControlColor,
        /// <summary>
        /// 表单标签
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "form-label")]
        FormLabel,
        /// <summary>
        /// 校验通过状态
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "was-validated")]
        WasValidated
    }
}

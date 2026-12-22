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
    [GuidAttribute("b9d77403-063f-4d40-8dea-aff4eea3f1d2")] //0374d7b93f06404d8deaaff4eea3f1d2
    public enum ModalCssName
    {
        /// <summary>
        /// 模态窗（首层）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal")]
        Modal,
        /// <summary>
        /// 模态窗对话框
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-dialog")]
        ModalDialog,
        /// <summary>
        /// 模态窗对话框内容器
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-content")]
        ModalContent,
        /// <summary>
        /// 模态窗对话框头部
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-header")]
        ModalHeader,
        /// <summary>
        /// 模态窗对话框标题
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-title")]
        ModalTitle,
        /// <summary>
        /// 模态窗对话框主体
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-body")]
        ModalBody,
        /// <summary>
        /// 模态窗对话框底部
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "modal-footer")]
        ModalFooter,
        /// <summary>
        /// 提示框
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "038fb16a14289d4ea9deb82ef2a0f3c0", FixedName = "ea-modal-alert")]
        ModalAlert,
        /// <summary>
        /// 确认框
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "038fb169c0437549b6881a89f2ed0f07", FixedName = "ea-modal-confirm")]
        ModalConfirm,
        /// <summary>
        /// 模态框背景遮罩
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-backdrop")]
        ModalBackdrop,
        /// <summary>
        /// 对话框居中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-dialog-centered")]
        ModalDialogCentered,
        /// <summary>
        /// 对话框可滚动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-dialog-scrollable")]
        ModalDialogScrollable,
        /// <summary>
        /// 全屏模态框
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen")]
        ModalFullscreen,
        /// <summary>
        /// 全屏模态框（lg 及以下）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen-lg-down")]
        ModalFullscreenLgDown,
        /// <summary>
        /// 全屏模态框（md 及以下）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen-md-down")]
        ModalFullscreenMdDown,
        /// <summary>
        /// 全屏模态框（sm 及以下）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen-sm-down")]
        ModalFullscreenSmDown,
        /// <summary>
        /// 全屏模态框（xl 及以下）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen-xl-down")]
        ModalFullscreenXlDown,
        /// <summary>
        /// 全屏模态框（xxl 及以下）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-fullscreen-xxl-down")]
        ModalFullscreenXxlDown,
        /// <summary>
        /// 模态框（大）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-lg")]
        ModalLg,
        /// <summary>
        /// 模态框（小）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-sm")]
        ModalSm,
        /// <summary>
        /// 模态框静态背景
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-static")]
        ModalStatic,
        /// <summary>
        /// 模态框（超大）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "modal-xl")]
        ModalXl
    }
}

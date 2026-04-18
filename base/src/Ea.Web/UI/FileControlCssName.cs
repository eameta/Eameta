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
using Ea.Web.Data.File;

namespace Ea.Web.UI
{
    /// <summary>
    /// 文件控件显示样式
    /// </summary>
    [EnumCssTarget(typeof(BentityFileView))]
    [EnumCssTarget(typeof(BentityFileListView))]
    [EnumCssGroup]
    [GuidAttribute("4ef66c03-c029-4de2-8b42-fe48ca80dab7")] //036cf64e29c0e24d8b42fe48ca80dab7
    public enum FileControlCssName
    {
        /// <summary>
        /// 文件列表编辑
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036cf64ef6bba74aa3b1a9ed28a15dc2", FixedName = "ea-file-list-input")] //4ef66c03-bbf6-4aa7-a3b1-a9ed28a15dc2
        FileListInput,
        /// <summary>
        /// 文件列表编辑（缩略图方式）
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393650bb1fa6f4989d3e7c64829a0ef", FixedName = "ea-file-list-thumb-input")] //0b659303-fab1-496f-89d3-e7c64829a0ef
        FileListThumbInput,
        /// <summary>
        /// 文件编辑
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393650c95b3fe4d87f61f4ed75c2e2b", FixedName = "ea-file-input")] //0c659303-b395-4dfe-87f6-1f4ed75c2e2b
        FileInput,
        /// <summary>
        /// 文件编辑（缩略图方式）
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039361fca827a54b9c4b4d5175ed6b2e", FixedName = "ea-file-thumb-input")] //fc619303-27a8-4ba5-9c4b-4d5175ed6b2e
        FileThumbInput,
        /// <summary>
        /// 文件列表显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d394846a9574d8db5167dc83cfbf0", FixedName = "ea-file-list-view")] //48396d03-a946-4d57-8db5-167dc83cfbf0
        FileListView,
        /// <summary>
        /// 文件列表缩略图显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d3d9a90483644ac8d37d79e420a5f", FixedName = "ea-file-list-thumb")] //9a3d6d03-4890-4436-ac8d-37d79e420a5f
        FileListThumb,
        /// <summary>
        /// 文件缩略图显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039e9f3fffab6542a29569f3fa7c17c0", FixedName = "ea-file-thumb")] //3f9f9e03-abff-4265-a295-69f3fa7c17c0
        FileThumb,
        /// <summary>
        /// 文件显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039e9f3c51a6ad47a24f4f761bd16d78", FixedName = "ea-file-view")] //3c9f9e03-a651-47ad-a24f-4f761bd16d78
        FileView
    }
}

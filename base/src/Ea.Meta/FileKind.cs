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

namespace Ea
{
    /// <summary>
    /// 文件类型分类（用于应用级文件大小上限）
    /// </summary>
    public enum FileKind
    {
        /// <summary>
        /// 其他文件（使用 ApplicationCustom.FileMaxSizeK）
        /// </summary>
        Default = 0,

        /// <summary>
        /// 图片（使用 ApplicationCustom.ImageMaxSizeK）
        /// </summary>
        Image = 1,

        /// <summary>
        /// 视频/音频（使用 ApplicationCustom.VideoMaxSizeK）
        /// </summary>
        Video = 2
    }
}

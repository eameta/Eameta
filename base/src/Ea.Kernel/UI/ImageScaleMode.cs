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
using System.Linq;
using System.Text;

namespace Ea.UI
{
    /// <summary>
    /// 图片缩放模式
    /// </summary>
    public enum ImageScaleMode
    {
        /// <summary>
        /// 不保持纵横比例缩放图片，使图片的宽高完全拉伸至填满image元素
        /// </summary>
        ScaleToFill,
        /// <summary>
        /// 保持纵横比缩放图片，使图片的长边能完全显示出来，也就是说，可以完整地将图片显示出来
        /// </summary>
        AspectFit,
        /// <summary>
        /// 保持横纵比缩放图片，只保证图片的短边能完全显示出来，图片通常只在水平或垂直方向是完整的，另一方向将会发生截取
        /// </summary>
        AspectFill,
        /// <summary>
        /// 宽度不变，高度自动变化，保持原图宽高比不变
        /// </summary>
        WidthFix
    }
}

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
    /// 图片裁剪模式
    /// </summary>
    public enum ImageClipMode
    {
        /// <summary>
        /// 上左对齐
        /// </summary>
        LeftTop,
        /// <summary>
        /// 上中对齐
        /// </summary>
        CenterTop,
        /// <summary>
        /// 上右对齐
        /// </summary>
        RightTop,
        /// <summary>
        /// 中左对齐
        /// </summary>
        LeftMiddle,
        /// <summary>
        /// 中中对齐
        /// </summary>
        CenterMiddle,
        /// <summary>
        /// 中右对齐
        /// </summary>
        RightMiddle,
        /// <summary>
        /// 左下对齐
        /// </summary>
        LeftBottom,
        /// <summary>
        /// 中下对齐
        /// </summary>
        CenterBottom,
        /// <summary>
        /// 右下对齐
        /// </summary>
        RightBottom
    }
}

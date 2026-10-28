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

namespace Ea.Data
{
    /// <summary>
    /// 图片文件或图片文件列表应实现的接口
    /// </summary>
    public interface IImageBfield
    {
        /// <summary>
        /// 图片显示宽度
        /// </summary>
        int ImageDisplayWidth
        {
            get;
            set;
        }

        /// <summary>
        /// 图片显示高度
        /// </summary>
        int ImageDisplayHeight
        {
            get;
            set;
        }

        /// <summary>
        /// 缩略图显示宽度
        /// </summary>
        int ImageThumbDisplayWidth
        {
            get;
            set;
        }

        /// <summary>
        /// 缩略图显示高度
        /// </summary>
        int ImageThumbDisplayHeight
        {
            get;
            set;
        }

    }
}

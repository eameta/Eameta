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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// HTML内容（直接文本或HTML文本）的呈现位置
    /// </summary>
    public enum HtmlContentPosition
    {
        /// <summary>
        /// 前面
        /// </summary>
        Begin,
        /// <summary>
        /// 前面（后留空白间隔）
        /// </summary>
        BeginSpace,
        /// <summary>
        /// 末尾
        /// </summary>
        End,
        /// <summary>
        /// 末尾（前留空白间隔）
        /// </summary>
        SpaceEnd
    }
}

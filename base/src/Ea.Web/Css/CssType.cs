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

namespace Ea.Web.Css
{
    /// <summary>
    /// 样式表类型
    /// </summary>
    public enum CssType
    {
        /// <summary>
        /// 必要重要样式（必须加载在页面头部加载，优先级最高，顺序在最前）
        /// </summary>
        NecessaryImportant,
        /// <summary>
        /// 必要普通样式（必须加载在页面头部加载，优先级低于重要脚本，顺序在必要重要样式之后）
        /// </summary>
        NecessaryNormal,
        /// <summary>
        /// 可选样式（在页面头部加载，但可根据页面配置来决定加载与否）
        /// </summary>
        Optional,
        /// <summary>
        /// 私有样式（由控件来决定是否加载，且加载位置与控件相同）
        /// </summary>
        Private
    }
}

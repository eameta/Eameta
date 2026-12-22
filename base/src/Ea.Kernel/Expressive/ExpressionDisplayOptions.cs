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

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式友好文本显示选项
    /// </summary>
    public sealed class ExpressionDisplayOptions
    {
        /// <summary>
        /// 默认选项（别名为“空(默认)”的数据源不显示名称）
        /// </summary>
        /// <remarks>
        /// 这是共享实例，需要不同取值时应 new 一个实例。
        /// </remarks>
        public static readonly ExpressionDisplayOptions Default = new ExpressionDisplayOptions();

        /// <summary>
        /// 是否隐藏别名为空（设计器中显示为“空(默认)”）的数据源的名称
        /// </summary>
        /// <remarks>
        /// 空别名表示该数据源是当前主要数据，友好文本可以省略数据源名，这样看起来更简单直白。
        /// 默认隐藏；设为 false 可保留“数据源名:字段”的旧样式。
        /// </remarks>
        public bool HideEmptyAliasSourceName { get; set; } = true;
    }
}

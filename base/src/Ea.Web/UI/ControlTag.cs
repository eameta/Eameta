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
    /// 控件分类
    /// </summary>
    public enum ControlTag
    {
        /// <summary>
        /// 排版
        /// </summary>
        Typography,
        /// <summary>
        /// 数据表
        /// </summary>
        Entity,
        /// <summary>
        /// 数据字段
        /// </summary>
        Field,
        /// <summary>
        /// 重复式
        /// </summary>
        Repeatable,
        /// <summary>
        /// 导航
        /// </summary>
        Nav,
        /// <summary>
        /// 查询
        /// </summary>
        Query,
        /// <summary>
        /// 简单数据
        /// </summary>
        Data,
        /// <summary>
        /// 应用类
        /// </summary>
        Application,
        /// <summary>
        /// 框架布局
        /// </summary>
        Scaffolding,
        /// <summary>
        /// 其它
        /// </summary>
        Other
    }
}

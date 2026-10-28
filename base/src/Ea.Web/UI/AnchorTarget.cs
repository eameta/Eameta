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
    /// 常用链接目标
    /// </summary>
    public enum AnchorTarget
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 新窗口
        /// </summary>
        Blank,
        /// <summary>
        /// 本窗口
        /// </summary>
        Self,
        /// <summary>
        /// 父窗口
        /// </summary>
        Parent,
        /// <summary>
        /// 最上级窗口
        /// </summary>
        Top,
        /// <summary>
        /// 新多文档窗口
        /// </summary>
        Mdi,
        /// <summary>
        /// 模式对话窗口
        /// </summary>
        Modal,
        /// <summary>
        /// 母板页占位区
        /// </summary>
        MasterPagePlaceHolder,
        /// <summary>
        /// 局部刷新面板
        /// </summary>
        PartialPanel,
        /// <summary>
        /// 局部刷新整页
        /// </summary>
        PartialBody
    }
}

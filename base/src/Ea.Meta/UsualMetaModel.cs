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

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public enum UsualMetaModel
    {
        /// <summary>
        /// 表
        /// </summary>
        Bentity,
        /// <summary>
        /// 表间联动
        /// </summary>
        BentityComputing,
        /// <summary>
        /// 字段
        /// </summary>
        Bfield,
        /// <summary>
        /// 侦听器
        /// </summary>
        DataListening,
        /// <summary>
        /// 范围规则
        /// </summary>
        DataPurviewRule,
        /// <summary>
        /// 触发器
        /// </summary>
        DataTrigger,
        /// <summary>
        /// 表内计算
        /// </summary>
        Innercomputing,
        /// <summary>
        /// 模块
        /// </summary>
        Module,
        /// <summary>
        /// 模块组
        /// </summary>
        ModuleGroup,
        /// <summary>
        /// 操作
        /// </summary>
        Operation,
        /// <summary>
        /// 布局
        /// </summary>
        Presence,
        /// <summary>
        /// 权限点
        /// </summary>
        PurviewPoint,
        /// <summary>
        /// 查询
        /// </summary>
        Query
    }
}

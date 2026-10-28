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

namespace Ea.Data
{
    /// <summary>
    /// 实体标签接口，实体标签代表了一个或多个实体表，用于描述引用多表的目标
    /// </summary>
    /// <remarks>实体标签只能属于默认数据域，所以不声明数据域。</remarks>
    public interface IEntityTag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 短键（面向AI暴露，隐藏真实标签名）
        /// </summary>
        string ShortKey { get; }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 父标签
        /// </summary>
        string Parent { get; }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Entity entity);
    }
}

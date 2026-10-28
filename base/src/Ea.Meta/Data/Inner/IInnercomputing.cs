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
using Ea.Data.Expressive;
using Ea.Data.Island;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 表内运算接口
    /// </summary>
    public interface IInnercomputing
    {
        /// <summary>
        /// 实体表名
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 仅用于交互（即仅在编辑中使用）
        /// </summary>
        bool InteractiveOnly { get; }

        /// <summary>
        /// 唯一标识
        /// </summary>
        string Key { get; }

        /// <summary>
        /// 依赖字段范围
        /// </summary>
        JoinEntityFieldBits DependentFields { get; }

        /// <summary>
        /// 影响字段范围
        /// </summary>
        IEnumerable<EntityField> AffectedFields { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandBatcher"></param>
        /// <param name="start"></param>
        /// <param name="updatedFields"></param>
        void Execute(IRunningContext runningContext, DataIslandBatcher islandBatcher, Edata start, EntityFieldBits updatedFields);

        /// <summary>
        /// 循环依赖
        /// </summary>
        bool CyclicDependency
        {
            get;
            set;
        }
    }
}

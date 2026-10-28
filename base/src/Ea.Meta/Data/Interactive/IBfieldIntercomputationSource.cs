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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldIntercomputationSource : IMetaModel
    {
        /// <summary>
        /// 来源数据源前缀
        /// </summary>
        string SourceSourcePrefix { get; }

        /// <summary>
        /// 来源表
        /// </summary>
        Bentity SourceBentity { get; }

        /// <summary>
        /// 来源表达式上下文（用于查询或估值来源数据）
        /// </summary>
        ExpressionResource SourceExpressionResource { get; }

        /// <summary>
        /// 尝试获取来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        bool TryGetSource(IRunningContext runningContext, Edata current, out Edata source);

        /// <summary>
        /// 处理来源数据查询，加上当前已选数据约束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="criteria"></param>
        void ProcessSourceCriteria(IRunningContext runningContext, Edata current, ICriteria criteria);

        /// <summary>
        /// 所属字段交互计算
        /// </summary>
        BfieldIntercomputation Intercomputation { get; }

        /// <summary>
        /// 
        /// </summary>
        BfieldIntercomputationItemCollection Items { get; }
    }
}

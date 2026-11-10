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
using Ea.Data;
using Ea.Expressive;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合转换的发射上下文：收集"目标物理列 → 取值表达式"。
    /// 一个转换可能对应多个物理列（例如引用字段对应"实体名 + 标识"两列），
    /// 因此统一按物理列名收集，而不是假设一字段一列。
    /// </summary>
    public sealed class ConfluentEmitContext
    {
        private readonly Dictionary<string, Expression> expressions
            = new Dictionary<string, Expression>(StringComparer.OrdinalIgnoreCase);

        private readonly List<string> fieldNames = new List<string>();

        private readonly HashSet<string> mergeKeyFieldNames
            = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, Expression> mergeKeyExpressions
            = new Dictionary<string, Expression>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, ConvergingType> aggregations
            = new Dictionary<string, ConvergingType>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 创建 <see cref="ConfluentEmitContext"/> 对象。
        /// </summary>
        /// <param name="source"></param>
        internal ConfluentEmitContext(ConfluentSource source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            this.Source = source;
        }

        /// <summary>
        /// 所属数据源
        /// </summary>
        public ConfluentSource Source { get; }

        /// <summary>
        /// 是否含聚合转换（决定是否需要分组项）
        /// </summary>
        public bool IsConverging { get; set; }

        /// <summary>
        /// 已收集的目标物理列名（按加入顺序）
        /// </summary>
        public IList<string> FieldNames
        {
            get { return this.fieldNames; }
        }

        /// <summary>
        /// 合并基准项的物理列名集合
        /// </summary>
        public ISet<string> MergeKeyFieldNames
        {
            get { return this.mergeKeyFieldNames; }
        }

        /// <summary>
        /// 合并基准项对应的来源表达式（用于单条填充时把"目标当前值"变成来源条件）
        /// </summary>
        public IDictionary<string, Expression> MergeKeyExpressions
        {
            get { return this.mergeKeyExpressions; }
        }

        /// <summary>
        /// 目标物理列 → 聚合方式（由 ConvergingToBfield 登记）
        /// </summary>
        public IDictionary<string, ConvergingType> Aggregations
        {
            get { return this.aggregations; }
        }

        /// <summary>
        /// 登记一个目标物理列的聚合方式
        /// </summary>
        /// <param name="targetFieldName"></param>
        /// <param name="convergingType"></param>
        public void SetAggregation(string targetFieldName, ConvergingType convergingType)
        {
            if (!string.IsNullOrEmpty(targetFieldName))
            {
                this.aggregations[targetFieldName] = convergingType;
            }
        }

        /// <summary>
        /// 登记一个目标物理列的取值表达式
        /// </summary>
        /// <param name="targetFieldName">目标物理列名</param>
        /// <param name="expression">取值表达式</param>
        public void Set(string targetFieldName, Expression expression)
        {
            if (string.IsNullOrEmpty(targetFieldName))
            {
                throw new ConfluenceException("汇合转换产生了空的目标列名。");
            }

            ArgumentValidation.CheckNull(nameof(expression), expression);

            if (!this.expressions.ContainsKey(targetFieldName))
            {
                this.fieldNames.Add(targetFieldName);
            }

            this.expressions[targetFieldName] = expression;
        }

        /// <summary>
        /// 把目标物理列标记为合并基准项
        /// </summary>
        /// <param name="targetFieldName"></param>
        public void AddMergeKey(string targetFieldName)
        {
            if (!string.IsNullOrEmpty(targetFieldName))
            {
                this.mergeKeyFieldNames.Add(targetFieldName);
            }
        }

        /// <summary>
        /// 判断目标物理列是否为合并基准项
        /// </summary>
        /// <param name="targetFieldName"></param>
        /// <returns></returns>
        public bool IsMergeKey(string targetFieldName)
        {
            return this.mergeKeyFieldNames.Contains(targetFieldName);
        }

        /// <summary>
        /// 尝试获取目标物理列的取值表达式
        /// </summary>
        /// <param name="targetFieldName"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public bool TryGet(string targetFieldName, out Expression expression)
        {
            return this.expressions.TryGetValue(targetFieldName, out expression);
        }
    }
}

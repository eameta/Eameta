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
using Ea.Confluences.Conversions;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Confluences.Engine
{
    /// <summary>
    /// 把一个数据源的查询结果插入到指定表（INSERT ... SELECT）。
    /// 全程走 IDao/ICriteria 抽象，两种数据库一致。
    /// </summary>
    internal static class BatchInsertSelect
    {
        /// <summary>
        /// 执行一个数据源
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="source"></param>
        /// <param name="segment">摘要片段（普通表场景可为空）</param>
        /// <param name="targetTableName">目标表名（正式表或临时表）</param>
        /// <param name="intoTemporaryTable">目标是否为临时表（决定用哪个 Insert 重载）</param>
        /// <returns>本数据源的发射上下文（含基准项与聚合方式，供合并阶段收集）</returns>
        internal static ConfluentEmitContext Execute(
            IDao dao,
            ConfluentSource source,
            DateTimeSegment segment,
            string targetTableName,
            bool intoTemporaryTable)
        {
            ArgumentValidation.CheckNull(nameof(dao), dao);
            ArgumentValidation.CheckNull(nameof(source), source);

            ICriteria criteria = dao.CreateCriteria(source.EntityName);

            if (source.Condition != null)
            {
                criteria.Add(source.Condition);
            }

            source.AddSegmentTimeCondition(criteria, segment);

            if (source.Orders != null)
            {
                criteria.AddOrder(source.Orders);
            }

            ConfluentEmitContext context = source.CreateEmitContext();

            // 严格按目标实体的字段顺序发射 select 列：
            // Insert(...) 是按序号对齐的，列顺序错位会静默串列。
            List<string> fieldNames = new List<string>();
            List<KeyValuePair<string, Expression>> selects = new List<KeyValuePair<string, Expression>>();
            foreach (EntityField field in source.Confluence.TargetBentity.Entity.Fields)
            {
                Expression expression;
                if (!context.TryGet(field.Name, out expression))
                {
                    expression = CreateSegmentExpression(field, segment)
                                 ?? CreateDefaultExpression(field);
                }

                criteria.AddSelect(expression, field.Name);
                fieldNames.Add(field.Name);
                selects.Add(new KeyValuePair<string, Expression>(field.Name, expression));
            }

            // 有聚合时必须给出分组列，否则 MsSql 报 8120、PostgreSQL 报 42803
            // （典型现象：基准项 MaterialId 没有包含在聚合函数或 GROUP BY 中）。
            if (context.IsConverging)
            {
                ISet<string> aggregateFieldNames = CollectAggregateFieldNames(source);
                foreach (KeyValuePair<string, Expression> select in selects)
                {
                    if (aggregateFieldNames.Contains(select.Key))
                    {
                        // 聚合列本身不能进 GROUP BY
                        continue;
                    }

                    if (!ContainsVariable(select.Value))
                    {
                        // 常量列（片段起止时间、未映射列的默认值）不需要也不能进 GROUP BY
                        continue;
                    }

                    criteria.AddGroupBy(VariableName.CreateVariable(select.Key), false);
                }
            }

            // 聚合场景必须有分组项，否则整个片段会被压成一行
            if (context.IsConverging
                && criteria.GroupByCount == 0
                && !source.PermitNoFixedItem
                && context.MergeKeyFieldNames.Count == 0)
            {
                throw new ConfluenceException(
                    $"数据源“{source.Brief}”含聚合但未配置基准项（IsMergeReference），"
                    + "会产生错误的单行结果。");
            }

            if (!context.IsConverging)
            {
                criteria.Distinct();
            }

            if (intoTemporaryTable)
            {
                // 写临时表只有这一个重载可用（Insert(entity, fieldNames, criteria) 不支持临时表）
                dao.Insert(targetTableName, criteria);
                return context;
            }

            dao.Insert(targetTableName, fieldNames.ToArray(), criteria);
            return context;
        }

        /// <summary>
        /// 收集"聚合列"的目标字段名：由声明 <see cref="AbstractConfluentConversion.IsConverging"/> 的转换决定。
        /// <para>
        /// 这比解析表达式树更稳：`ConvergingToBfield` 与勾了"含聚合"的 `ExpressionToBfield` 都会 override 该属性。
        /// </para>
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private static ISet<string> CollectAggregateFieldNames(ConfluentSource source)
        {
            HashSet<string> results = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (AbstractConfluentConversion conversion in source.Conversions)
            {
                if (conversion.IsConverging && !string.IsNullOrEmpty(conversion.TargetBfieldName))
                {
                    results.Add(conversion.TargetBfieldName);
                }
            }

            return results;
        }

        /// <summary>
        /// 表达式里是否引用了字段（没有引用即常量列）。
        /// 常量列不需要也不能进 GROUP BY（MsSql 不允许常量表达式出现在 GROUP BY 中）。
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        private static bool ContainsVariable(Expression expression)
        {
            if (expression == null)
            {
                return false;
            }

            foreach (VariableExpression variable in VariableExpression.FindAll(expression))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 片段时间字段的两列常量
        /// </summary>
        private static Expression CreateSegmentExpression(EntityField field, DateTimeSegment segment)
        {
            if (segment == null)
            {
                return null;
            }

            if (string.Equals(field.Name, Confluence.ITEM_OF_STARTING_TIME, StringComparison.OrdinalIgnoreCase))
            {
                return ValueExpression.Create(segment.Start);
            }

            if (string.Equals(field.Name, Confluence.ITEM_OF_END_TIME, StringComparison.OrdinalIgnoreCase))
            {
                return ValueExpression.Create(segment.End);
            }

            return null;
        }

        /// <summary>
        /// 未映射的列补空值常量，保证列数与目标表一致
        /// </summary>
        private static Expression CreateDefaultExpression(EntityField field)
        {
            object value = field.InitialObjectValue;
            if (value == null)
            {
                value = field.DataType.EmptyValue;
            }

            if (value == null)
            {
                return new StringExpression(string.Empty);
            }

            return ValueExpression.Create(value);
        }
    }
}

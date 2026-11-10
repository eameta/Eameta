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
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Confluences.Engine
{
    /// <summary>
    /// 汇合填充器：用数据源就地填充单条目标数据，以及按条件批量刷新。
    /// </summary>
    internal static class ConfluentFiller
    {
        /// <summary>
        /// 用汇合数据源填充单条目标数据（就地修改，不保存）。
        /// "取一条"的语义必须保留：顺序审批类场景依赖它。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <returns>实际写入的列数</returns>
        internal static int UpdateSingle(IRunningContext runningContext, ConfluentSource source, Edata target)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(source), source);
            ArgumentValidation.CheckNull(nameof(target), target);

            if (source.Conversions.Count == 0 || source.Bentity == null)
            {
                return 0;
            }

            IDao dao = runningContext.Actuator<IDao>();
            ConfluentEmitContext context = source.CreateEmitContext();

            ICriteria criteria = dao.CreateCriteria(source.EntityName);
            if (source.Condition != null)
            {
                criteria.Add(source.Condition);
            }

            // 基准项：把目标数据当前的值变成来源的等值条件（不产生自连接）
            foreach (KeyValuePair<string, Expression> pair in context.MergeKeyExpressions)
            {
                if (!target.Entity.Fields.Contains(pair.Key))
                {
                    continue;
                }

                object targetValue = target[pair.Key];
                if (targetValue == null)
                {
                    continue;
                }

                criteria.Add(new EqExpression(pair.Value, ValueExpression.Create(targetValue)));
            }

            List<string> targetFieldNames = new List<string>();
            List<string> aliases = new List<string>();
            List<string> sourceVariableNames = new List<string>();

            foreach (string fieldName in context.FieldNames)
            {
                Expression expression;
                if (!context.TryGet(fieldName, out expression))
                {
                    continue;
                }

                string alias = "v" + aliases.Count;
                criteria.AddSelect(expression, alias);

                targetFieldNames.Add(fieldName);
                aliases.Add(alias);

                // 纯字段表达式的结果会写进 Edata 的字段槽位，其余表达式进 Items[alias]
                VariableExpression variable = expression as VariableExpression;
                sourceVariableNames.Add(
                    variable != null && source.Bentity.Entity.Fields.Contains(variable.Name)
                        ? variable.Name
                        : null);
            }

            if (targetFieldNames.Count == 0)
            {
                return 0;
            }

            if (source.Orders != null)
            {
                criteria.AddOrder(source.Orders);
            }

            criteria.SetMaxResults(1);

            Edata row = criteria.UniqueResult();
            if (row == null)
            {
                // 没有匹配来源数据：不改动目标数据
                return 0;
            }

            int updated = 0;
            for (int i = 0; i < targetFieldNames.Count; i++)
            {
                object value;
                bool found;

                if (sourceVariableNames[i] != null)
                {
                    value = row[sourceVariableNames[i]];
                    found = value != null;
                }
                else
                {
                    found = row.Items.TryGetValue(aliases[i], out value);
                }

                if (!found || !target.Entity.Fields.Contains(targetFieldNames[i]))
                {
                    continue;
                }

                target[targetFieldNames[i]] = value;
                updated++;
            }

            return updated;
        }

        /// <summary>
        /// 普通表的批量刷新：把满足条件的目标数据全部按汇合重算一遍。
        /// <para>
        /// 优先走"一次 SQL 批量更新"（目标表 JOIN 来源表，构造条件见 <see cref="TryCreateBatchPlan"/>）；
        /// 任意一个数据源无法构造批量计划时**整体**退化为逐条填充，避免"部分批量、部分逐条"的语义漂移。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="confluence"></param>
        /// <param name="targetCriterion"></param>
        /// <returns>被更新的行数</returns>
        internal static int RefreshAll(IRunningContext runningContext, Confluence confluence, Expression targetCriterion)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(confluence), confluence);

            IDao dao = runningContext.Actuator<IDao>();

            Bentity targetBentity = confluence.TargetBentity;
            if (targetBentity == null || !targetBentity.Entity.HasIdField)
            {
                // 无主键的表无法用 JOIN 批量更新（Driver 会抛明确异常）
                return RefreshAllByRow(runningContext, dao, confluence, targetCriterion);
            }

            // 先为所有数据源构造批量计划，任何一个失败就整体退化
            List<BatchPlan> plans = new List<BatchPlan>();
            foreach (ConfluentSource source in confluence.Sources)
            {
                if (source.Disabled || source.Conversions.Count == 0 || source.Bentity == null)
                {
                    continue;
                }

                BatchPlan plan = TryCreateBatchPlan(dao, confluence, targetBentity, source, targetCriterion);
                if (plan == null)
                {
                    return RefreshAllByRow(runningContext, dao, confluence, targetCriterion);
                }

                plans.Add(plan);
            }

            if (plans.Count == 0)
            {
                return 0;
            }

            int affected = 0;
            foreach (BatchPlan plan in plans)
            {
                affected += dao.Update(plan.FieldNames, plan.Criteria);
            }

            return affected;
        }

        /// <summary>
        /// 构造一个数据源的批量更新计划；无法安全批量时返回 null（调用方整体退化为逐条）。
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="confluence"></param>
        /// <param name="targetBentity"></param>
        /// <param name="source"></param>
        /// <param name="targetCriterion"></param>
        /// <returns></returns>
        private static BatchPlan TryCreateBatchPlan(
            IDao dao, Confluence confluence, Bentity targetBentity, ConfluentSource source, Expression targetCriterion)
        {
            ConfluentEmitContext context = source.CreateEmitContext();

            List<string> fieldNames = new List<string>();
            List<Expression> expressions = new List<Expression>();
            foreach (string fieldName in context.FieldNames)
            {
                Expression expression;
                if (!context.TryGet(fieldName, out expression))
                {
                    continue;
                }

                if (!targetBentity.Entity.Fields.Contains(fieldName))
                {
                    continue;
                }

                fieldNames.Add(fieldName);
                expressions.Add(expression);
            }

            if (fieldNames.Count == 0)
            {
                return null;
            }

            // 基准项：必须是纯字段，才能改写成两侧都是列引用的 JOIN 条件；
            // 否则拼接出来的 UPDATE 会变成笛卡尔积（错值且极慢）。
            if (context.MergeKeyExpressions.Count == 0)
            {
                return null;
            }

            ICriteria criteria = dao.CreateCriteria(confluence.TargetEntityName);
            if (targetCriterion != null)
            {
                criteria.Add(targetCriterion);
            }

            string prefix = criteria.GenerateSourcePrefix();

            Expression joinExpression = null;
            foreach (KeyValuePair<string, Expression> pair in context.MergeKeyExpressions)
            {
                VariableExpression sourceVariable = pair.Value as VariableExpression;
                if (sourceVariable == null || !targetBentity.Entity.Fields.Contains(pair.Key))
                {
                    return null;
                }

                Expression condition = new EqExpression(
                    new VariableExpression(new VariableName(prefix, null, sourceVariable.Name)),
                    new VariableExpression(pair.Key));

                joinExpression = joinExpression == null ? condition : Expression.And(joinExpression, condition);
            }

            ICriteria joinCriteria;
            criteria.Join(JoinType.InnerJoin, source.EntityName, prefix, joinExpression, out joinCriteria);

            if (source.Condition != null)
            {
                joinCriteria.Add(source.Condition);
            }

            for (int i = 0; i < expressions.Count; i++)
            {
                criteria.AddSelect(PrefixVariables(expressions[i], prefix), fieldNames[i]);
            }

            if (source.IsConverging)
            {
                // 聚合列要求非聚合列出现在 GROUP BY 中（PostgreSQL 尤其严格）
                criteria.AddGroupBy(VariableName.CreateVariable(targetBentity.Entity.IdFieldName), false);
            }

            return new BatchPlan
            {
                FieldNames = fieldNames.ToArray(),
                Criteria = criteria,
            };
        }

        /// <summary>
        /// 把表达式里未带前缀的字段引用改写为指定来源前缀（两侧都出现同名列时必需）。
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        internal static Expression PrefixVariables(Expression expression, string prefix)
        {
            if (expression == null)
            {
                return null;
            }

            return expression.Replace(delegate(Expression item)
            {
                VariableExpression variable = item as VariableExpression;
                if (variable == null)
                {
                    return item;
                }

                if (!string.IsNullOrEmpty(variable.VariableName.SourcePrefix)
                    || !string.IsNullOrEmpty(variable.VariableName.JoinPrefix))
                {
                    return item;
                }

                return new VariableExpression(new VariableName(prefix, null, variable.Name));
            });
        }

        /// <summary>
        /// 逐条刷新（原实现）：每个目标行按数据源就地填充后保存。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="confluence"></param>
        /// <param name="targetCriterion"></param>
        /// <returns></returns>
        private static int RefreshAllByRow(
            IRunningContext runningContext, IDao dao, Confluence confluence, Expression targetCriterion)
        {
            ICriteria criteria = dao.CreateCriteria(confluence.TargetEntityName);
            if (targetCriterion != null)
            {
                criteria.Add(targetCriterion);
            }

            int affected = 0;
            foreach (Edata data in criteria.List())
            {
                int updated = 0;
                foreach (ConfluentSource source in confluence.Sources)
                {
                    if (source.Disabled)
                    {
                        continue;
                    }

                    updated += UpdateSingle(runningContext, source, data);
                }

                if (updated > 0)
                {
                    dao.Update(data);
                    affected++;
                }
            }

            return affected;
        }

        /// <summary>
        /// 批量更新计划
        /// </summary>
        private sealed class BatchPlan
        {
            internal string[] FieldNames { get; set; }

            internal ICriteria Criteria { get; set; }
        }
    }
}
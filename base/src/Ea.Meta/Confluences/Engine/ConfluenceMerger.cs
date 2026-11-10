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
using System.Reflection;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Confluences.Engine
{
    /// <summary>
    /// 摘要片段的合并算法：
    /// 一个事务内「清段 → 各源写临时表 → 按基准项收敛 → 回插正式表 → 公式重算」。
    /// </summary>
    internal static class ConfluenceMerger
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 重算一个摘要片段。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="confluence"></param>
        /// <param name="segment"></param>
        /// <returns>回插的行数</returns>
        internal static int Merge(IRunningContext runningContext, Confluence confluence, DateTimeSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(confluence), confluence);
            ArgumentValidation.CheckNull(nameof(segment), segment);

            ITransactionalRunningContext transaction
                = runningContext.BeginTransaction(
                    "汇合片段：" + confluence.TargetEntityName + " [" + segment + "]");

            try
            {
                IDao dao = transaction.Actuator<IDao>();

                // 1) 清段
                dao.Delete(dao.CreateCriteria(confluence.TargetEntityName)
                    .Add(VariableExpression.Eq(Confluence.ITEM_OF_STARTING_TIME, segment.Start))
                    .Add(VariableExpression.Eq(Confluence.ITEM_OF_END_TIME, segment.End)));

                HashSet<string> mergeKeyFieldNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, ConvergingType> aggregations
                    = new Dictionary<string, ConvergingType>(StringComparer.OrdinalIgnoreCase);

                int inserted;
                using (TemporaryScope scope = TemporaryScope.Create(transaction, confluence.TargetEntityName))
                {
                    // 2) 逐源写入临时表（顺序有意义：自增序与聚合分组依赖源内顺序）
                    foreach (ConfluentSource source in confluence.Sources)
                    {
                        if (source.Disabled)
                        {
                            continue;
                        }

                        ConfluentEmitContext context;
                        try
                        {
                            context = BatchInsertSelect.Execute(
                                dao, source, segment, scope.TableName, true);
                        }
                        catch (Exception ex)
                        {
                            // 必须带上数据源身份，否则用户只知道"汇合失败"却不知道是哪个源
                            throw new ConfluenceException(
                                $"执行数据源“{source.Brief}”的汇合时发生错误。", ex);
                        }

                        foreach (string fieldName in context.MergeKeyFieldNames)
                        {
                            mergeKeyFieldNames.Add(fieldName);
                        }

                        foreach (KeyValuePair<string, ConvergingType> pair in context.Aggregations)
                        {
                            aggregations[pair.Key] = pair.Value;
                        }
                    }

                    // 3) 收敛并回插
                    inserted = MergeIntoTarget(
                        dao, confluence, scope.TableName, mergeKeyFieldNames, aggregations);
                }

                // 4) 公式重算（必须在数据全部落表之后）
                RecalculateFormulas(transaction, dao, confluence, segment);

                transaction.CommitTransaction();
                return inserted;
            }
            finally
            {
                transaction.Dispose();
            }
        }

        /// <summary>
        /// 把临时表中的多源数据按「基准项 + 时间段」收敛后插入正式表。
        /// </summary>
        private static int MergeIntoTarget(
            IDao dao,
            Confluence confluence,
            string temporaryTableName,
            ISet<string> mergeKeyFieldNames,
            IDictionary<string, ConvergingType> aggregations)
        {
            Entity target = confluence.TargetBentity.Entity;

            HashSet<string> keys = new HashSet<string>(mergeKeyFieldNames, StringComparer.OrdinalIgnoreCase)
            {
                Confluence.ITEM_OF_STARTING_TIME,
                Confluence.ITEM_OF_END_TIME,
            };

            ICriteria criteria = dao.CreateCriteria(confluence.TargetEntityName)
                .SetTemporaryTable(temporaryTableName);

            foreach (EntityField field in target.Fields)
            {
                if (keys.Contains(field.Name))
                {
                    // 基准列：既作分组项，也作输出列
                    criteria.AddGroupBy(new VariableExpression(field.Name), true);
                }
                else
                {
                    criteria.AddSelect(CreateMergeExpression(field, aggregations));
                }
            }

            return dao.Insert(confluence.TargetEntityName, criteria);
        }

        /// <summary>
        /// 非基准列的收敛方式由转换声明决定，不要靠字段类型猜。
        /// 未声明聚合方式的列取 Max，保证分组合法且结果确定。
        /// </summary>
        private static Expression CreateMergeExpression(
            EntityField field,
            IDictionary<string, ConvergingType> aggregations)
        {
            VariableExpression value = new VariableExpression(field.Name);

            ConvergingType convergingType;
            if (aggregations.TryGetValue(field.Name, out convergingType))
            {
                switch (convergingType)
                {
                    case ConvergingType.Sum:
                        return new SumExpression(value);
                    case ConvergingType.Avg:
                        return new AvgExpression(value);
                    case ConvergingType.Min:
                        return new MinExpression(value);
                    case ConvergingType.Max:
                        return new MaxExpression(value);
                    case ConvergingType.Count:
                        return new CountExpression();
                }
            }

            return new MaxExpression(value);
        }

        /// <summary>
        /// 重算片段的字段公式。
        /// 字段公式重算依赖目标数据的标识（dao.Update(Edata) 按标识定位），
        /// 因此无标识的摘要表不支持这一步，跳过并记录。
        /// </summary>
        private static void RecalculateFormulas(
            IRunningContext runningContext,
            IDao dao,
            Confluence confluence,
            DateTimeSegment segment)
        {
            if (!confluence.TargetBentity.Entity.HasIdField)
            {
                Logger.Debug(
                    "摘要表 " + confluence.TargetEntityName + " 无标识字段，跳过片段公式重算。");
                return;
            }

            foreach (Edata data in dao.CreateCriteria(confluence.TargetEntityName)
                         .Add(VariableExpression.Eq(Confluence.ITEM_OF_STARTING_TIME, segment.Start))
                         .Add(VariableExpression.Eq(Confluence.ITEM_OF_END_TIME, segment.End))
                         .List())
            {
                confluence.TargetBentity.CalculateFormulas(runningContext, data);

                if (data.IsUpdated())
                {
                    dao.Update(data);
                }
            }
        }
    }
}

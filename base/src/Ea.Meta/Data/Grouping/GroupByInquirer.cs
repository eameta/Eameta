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

using Ea.Data.Expressive;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 分组报表查询器
    /// </summary>
    public sealed class GroupByInquirer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupBy"></param>
        public GroupByInquirer(IRunningContext runningContext, GroupBy groupBy)
        {
            GroupBy = groupBy;
            Result = new GroupByResult(groupBy);
        }

        /// <summary>
        /// 
        /// </summary>
        public GroupBy GroupBy
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public OrderCollection Orders
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public PagingInfo PagingInfo
        {
            get;
            set;
        }

        /// <summary>
        /// 查询结果
        /// </summary>
        public GroupByResult Result
        {
            get;
            private set;
        }

        #region 主数据查询

        /// <summary>
        /// 主数据查询
        /// </summary>
        /// <param name="runningContext"></param>
        public void Inquire(IRunningContext runningContext)
        {
            Dictionary<string, object> aggregationAll;
            if (GroupBy.AggregationAllExpressions.Count > 0)
            {
                aggregationAll = InquireAll(runningContext);
            }
            else
            {
                aggregationAll = new();
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(GroupBy.EntityName);
            AliasExpressionMap aliasMap = new AliasExpressionMap();

            List<Expression> defaultOrders = new List<Expression>();

            foreach (GroupByColumn column in GroupBy.Columns)
            {
                foreach (GroupByItem item in column.Items)
                {
                    string alias = criteria.GenerateSelectAlias();
                    aliasMap.Add(runningContext, alias, item.Expression);
                    if (GroupBy.HasAggregation)
                    {
                        criteria.AddGroupBy(item.Expression, alias);
                        defaultOrders.Add(item.Expression);
                    }
                    else
                    {
                        criteria.AddSelect(item.Expression, alias);
                        defaultOrders.Add(item.Expression);
                    }
                }
            }

            foreach (GroupByValue value in GroupBy.Values)
            {
                foreach (GroupByItem item in value.Items)
                {
                    string alias = criteria.GenerateSelectAlias();
                    aliasMap.Add(runningContext, alias, item.Expression);
                    criteria.AddSelect(item.Replace(aggregationAll), alias);
                }
            }

            if (Orders != null && Orders.Count > 0)
            {
                foreach (Order order in Orders)
                {
                    criteria.AddOrder(new Order(GroupByItem.Replace(order.Expression, aggregationAll), order.Ascending));
                }
            }
            else
            {
                // 默认排序
                foreach (GroupByColumn column in GroupBy.Columns)
                {
                    if (column.OrderDirection.HasValue)
                    {
                        foreach (GroupByItem item in column.Items)
                        {
                            criteria.AddOrder(new Order(item.Expression, column.OrderDirection.Value));
                        }
                    }
                }

                foreach (GroupByValue value in GroupBy.Values)
                {
                    if (value.OrderDirection.HasValue)
                    {
                        foreach (GroupByItem item in value.Items)
                        {
                            criteria.AddOrder(new Order(item.Expression, value.OrderDirection.Value));
                        }
                    }
                }
            }

            ProcessCriteria(runningContext, criteria);
            PagingInfo pagingInfo = PagingInfo;
            if (pagingInfo != null && criteria.OrdersCount == 0)
            {
                // 无排序时，不能使用分页，否则会有语法错误
                // 为了避免错误，这里强行加入排序
                if (defaultOrders.Count > 0)
                {
                    defaultOrders.ForEach(expression => criteria.AddOrder(Order.Asc(expression)));
                }
                else
                {
                    pagingInfo = null;
                }
            }
            SimpleTable simpleTable = Inquiry.SimpleTable(criteria, ref pagingInfo);
            if (pagingInfo == null)
            {
                pagingInfo = new PagingInfo(Int32.MaxValue, 0, simpleTable.Rows.Count);
            }
            PagingInfo = pagingInfo;
            foreach(SimpleTableRow row in simpleTable.Rows)
            {
               Result.Add(ToEdata(aliasMap, row));
            }

            // 加入小计
            if (GroupBy.EnableSubtotal)
            {
                foreach(GroupByColumn column in GroupBy.Columns.Reverse())
                {
                    if (!column.IsSubtotal)
                    {
                        continue;
                    }

                    int columnCount = column.Index + 1;
                    List<Edata> subtotalDataList = InquireSubtotal(runningContext, column.Index, aggregationAll);
                    Result.AddSubtotals(columnCount, subtotalDataList);
                }
            }

            // 加入总计
            if (GroupBy.EnableTotal)
            {
                Edata total = InquireTotal(runningContext, aggregationAll);
                if (total != null)
                {
                    Result.AddTotal(total);
                }
            }

            // 排版
            Typeseter typeseter = new Typeseter(GroupBy);
            foreach(Edata data in Result.Main)
            {
                typeseter.Add(data);
            }

            if (GroupBy.EnableTotal)
            {
                typeseter.Add(Result.Total);
            }
        }

        #endregion

        #region 总计查询2

        /// <summary>
        /// 总计查询，包括值列总计和表达式中使用的总计
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Dictionary<string, object> InquireAll(IRunningContext runningContext)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(GroupBy.EntityName);
            AliasExpressionMap aliasMap = new AliasExpressionMap();

            foreach (Expression expression in GroupBy.AggregationAllExpressions)
            {
                string alias = criteria.GenerateSelectAlias();
                aliasMap.Add(runningContext, alias, expression);
                criteria.AddSelect(expression, alias);
            }

            ProcessCriteria(runningContext, criteria);
            SimpleTable simpleTable = criteria.GetSimpleTable();
            Dictionary<string, object> results = new Dictionary<string, object>();
            if (simpleTable.Rows.Count == 1)
            {
                SimpleTableRow row = simpleTable.Rows[0];
                SimpleTableDefine define = row.TableDefine;
                foreach (SimpleTableField field in define)
                {
                    var specs = aliasMap.Get(field.Name);
                    // 转换为高精度数，避免之后参与计算时因为整数运算导致的精度损失
                    results[specs.Item4] = Convert.ToDecimal(row[field.Name]);
                }
            }

            return results;
        }

        #endregion

        #region 小计查询

        /// <summary>
        /// 总计查询，包括值列总计和表达式中使用的总计
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="columnIndex">分组列索引</param>
        /// <param name="aggregationAll"></param>
        /// <returns></returns>
        private List<Edata> InquireSubtotal(IRunningContext runningContext, int columnIndex, Dictionary<string, object> aggregationAll)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(GroupBy.EntityName);
            AliasExpressionMap aliasMap = new AliasExpressionMap();

            foreach (GroupByColumn column in GroupBy.Columns)
            {
                if (column.Index > columnIndex)
                {
                    break;
                }

                foreach (GroupByItem item in column.Items)
                {
                    string alias = criteria.GenerateSelectAlias();
                    aliasMap.Add(runningContext, alias, item.Expression);
                    if (GroupBy.HasAggregation)
                    {
                        criteria.AddGroupBy(item.Expression, alias);
                    }
                    else
                    {
                        criteria.AddSelect(item.Expression, alias);
                    }
                    criteria.AddOrder(Order.Asc(item.Expression));
                }
            }

            foreach (GroupByValue value in GroupBy.Values)
            {
                foreach (GroupByItem item in value.Items)
                {
                    string alias = criteria.GenerateSelectAlias();
                    aliasMap.Add(runningContext, alias, item.Expression);
                    criteria.AddSelect(item.Replace(aggregationAll), alias);
                }
            }

            ProcessCriteria(runningContext, criteria);
            SimpleTable simpleTable = criteria.GetSimpleTable();
            List<Edata> results = new List<Edata>();
            foreach (SimpleTableRow row in simpleTable.Rows)
            {
                Edata data = ToEdata(aliasMap, row);
                GroupByTypeset.Ensure(GroupBy, data).SetSubtotal(columnIndex);
                results.Add(data);
            }

            return results;
        }

        #endregion

        #region 总计查询

        /// <summary>
        /// 总计查询，包括值列总计和表达式中使用的总计
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="aggregationAll"></param>
        /// <returns></returns>
        private Edata InquireTotal(IRunningContext runningContext, Dictionary<string, object> aggregationAll)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(GroupBy.EntityName);
            AliasExpressionMap aliasMap = new AliasExpressionMap();

            foreach (GroupByValue value in GroupBy.Values)
            {
                foreach (GroupByItem item in value.Items)
                {
                    string alias = criteria.GenerateSelectAlias();
                    aliasMap.Add(runningContext, alias, item.Expression);
                    criteria.AddSelect(item.Replace(aggregationAll), alias);
                }
            }

            ProcessCriteria(runningContext, criteria);
            SimpleTable simpleTable = criteria.GetSimpleTable();
            if (simpleTable.Rows.Count == 1)
            {
                Edata data = ToEdata(aliasMap, simpleTable.Rows[0]);
                GroupByTypeset.Ensure(GroupBy, data).IsTotal = true;
                return data;
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 处理查询接口，加入查询条件等
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        private void ProcessCriteria(IRunningContext runningContext, ICriteria criteria)
        {
            if (!Expression.IsNullOrEmpty(Condition))
            {
                criteria.Add(Condition);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        /// <param name="result"></param>
        /// <param name="row"></param>
        /// <returns></returns>
        private Edata ToEdata(AliasExpressionMap map, SimpleTableRow row)
        {
            SimpleTableDefine define = row.TableDefine;
            Edata main = new Edata(GroupBy.Bentity.Entity);
            foreach (SimpleTableField field in define)
            {
                var specs = map.Get(field.Name);
                if (specs.Item2)
                {
                    // 字段
                    if (string.IsNullOrEmpty(specs.Item3))
                    {
                        // 本表字段
                        main[specs.Item4] = row[field.Name];
                    }
                    else
                    {
                        // 关联表字段
                        Entity joinEntity = GroupBy.JoinEntities[specs.Item3];
                        main.GetJoin(specs.Item3, () => new Edata(joinEntity))[specs.Item4] = row[field.Name];
                    }
                }
                else
                {
                    // 表达式
                    main.Items[specs.Item4] = row[field.Name];
                }
            }
            return main;
        }

        /// <summary>
        /// 子聚合查询，即只取部分分组项的聚合查询
        /// </summary>
        private sealed class ConvergingWithSomeGroupBy
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="groupByCount">从左开始的分组数</param>
            /// <param name="expression">聚合表达式</param>
            ConvergingWithSomeGroupBy(int groupByCount, Expression expression)
            {
                GroupByCount = groupByCount;
                Expression = expression;
            }

            public int GroupByCount
            {
                get;
            }

            public Expression Expression
            {
                get;
            }
        }

        #region 表达式别名映射

        /// <summary>
        /// 表达式别名映射
        /// </summary>
        private sealed class AliasExpressionMap
        {
            private readonly Dictionary<string, (Expression, bool, string, string)> dictionary = new Dictionary<string, (Expression, bool, string, string)>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="alias"></param>
            /// <param name="expression"></param>
            public void Add(IRunningContext runningContext, string alias, Expression expression)
            {
                if (expression is VariableExpression variable)
                {
                    dictionary.Add(alias, (expression, true, variable.VariableName.JoinPrefix, variable.VariableName.FieldName));
                }
                else
                {
                    dictionary.Add(alias, (expression, false, null, expression.ToString()));
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="alias"></param>
            /// <returns></returns>
            public (Expression, bool, string, string) Get(string alias)
            {
                return dictionary[alias];
            }
        }

        #endregion

        #region 排版，计算单元格合并以及插入小计合计

        /// <summary>
        /// 排版，计算单元格合并以及插入小计合计
        /// </summary>
        private sealed class Typeseter
        {
            readonly GroupBy groupBy;
            readonly Edata[] currents;
            Edata previous;

            public Typeseter(GroupBy groupBy)
            {
                this.groupBy = groupBy;
                currents = new Edata[groupBy.Columns.Count];
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="data"></param>
            public void Add(Edata data)
            {
                // 初始化
                if (previous == null)
                {
                    for(int i = 0; i < currents.Length; i++)
                    {
                        currents[i] = data;
                        GroupByTypeset.Ensure(groupBy, data).Add(i);
                    }
                    previous = data;
                    return;
                }

                int matchedCount = groupBy.Columns.Compare(previous, data);
                for(int i = matchedCount; i < currents.Length; i++)
                {
                    currents[i] = data;
                }
                for (int i = 0; i < currents.Length; i++)
                {
                    GroupByTypeset.Ensure(groupBy, currents[i]).Add(i);
                }
                previous = data;
            }
        }

        #endregion
    }
}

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
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using Ea.Data.Caching;
using Ea.Data.Expressive;
using Ea.Data.Properties;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using Ea.Expressive;
using Ea.Security;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CriteriaLoader : AbstractEntityLoader
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly CriteriaImpl criteria;

        private ResultDistribution distribution;
        private SqlString identifierSelectClause;
        private SqlString anyShortDataItemSelectClause;
        private EntityField anyShortField;
        private SqlString selectClause;
        private SqlString afterFrom;
        private JoinFragment joinFragment;
        private SqlString condition;
        private SqlString groupBy;
        private SqlString orderBy;
        private SqlString forClause;

        private readonly SqlOptions sqlOptionsForCondition;
        private readonly SqlOptions sqlOptionsForValue;

        private readonly ExpressionEntry falseExpressionEntryInCondition;

        #region 创建

        /// <summary>
        /// 创建 <see cref="CriteriaLoader"/> 对象的新实例。
        /// </summary>
        /// <param name="factory">数据访问器工厂</param>
        /// <param name="persister">数据持久化器</param>
        /// <param name="criteria">查询标准约束</param>
        internal CriteriaLoader(DaoFactoryImpl factory, EntityPersister persister, CriteriaImpl criteria)
            : this(factory, persister, criteria, SqlOptions.Empty)
        {
        }

        /// <summary>
        /// 创建 <see cref="CriteriaLoader"/> 对象的新实例。
        /// </summary>
        /// <param name="factory">数据访问器工厂</param>
        /// <param name="persister">数据持久化器</param>
        /// <param name="criteria">查询标准约束</param>
        /// <param name="sqlOptions"></param>
        internal CriteriaLoader(DaoFactoryImpl factory, EntityPersister persister, CriteriaImpl criteria, SqlOptions sqlOptions)
            : base(factory, persister)
        {
            this.criteria = criteria;

            sqlOptionsForCondition = sqlOptions.AsCondition();
            sqlOptionsForValue = sqlOptions.AsValue();

            // 这里应该按照使用顺序来排列Join子句的顺序
            criteria.EnsureReduceEvaluated();

            falseExpressionEntryInCondition = GetFalseExpressionEntryInCondition();

            CreateSelectClause(factory);
            CreateConditionClause(factory);
            CreateGroupByClause(factory);
            CreateOrderByClause(factory);

            if (sqlOptionsForCondition.DisableTableAlias && criteria.Joins.Count > 0)
            {
                throw new QueryException("简单模式下不支持使用连接查询。");
            }

            CreateJoinClause(factory);

            if (factory.Driver.LockIsWith)
            {
                afterFrom = factory.Driver.BuildLockStatement(criteria.LockOptions);
            }
            else
            {
                forClause = factory.Driver.BuildLockStatement(criteria.LockOptions);
            }
        }

        #endregion

        #region 预组装查询子句

        /// <summary>
        /// 组装Join子句
        /// </summary>
        /// <param name="factory"></param>
        private void CreateJoinClause(DaoFactoryImpl factory)
        {
            joinFragment = factory.Driver.CreateOuterJoinFragment();

            // 确保Join语句已生成
            int index = 0;
            while (index < criteria.Joins.Count)
            {
                CriteriaImpl.JoinEntry join = criteria.Joins[index];
                if (join.Criteria.EntityName != null)
                {
                    ExpressionSqlAdapterManager.ToSqlString(factory, join.Condition.Criteria, SqlOptions.Empty, join.Condition.Expression);
                }
                else
                {
                    Subcriteria subcriteria = (Subcriteria) join.Criteria;
                    ((CriteriaImpl) subcriteria.InbuiltCriteria).GetSqlStringOfList(true);
                    ExpressionSqlAdapterManager.ToSqlString(factory, join.Condition.Criteria, SqlOptions.Empty, join.Condition.Expression);
                }
                index++;
            }

            // 排序，按照顺序加入Join子句
            index = 0;
            criteria.SortJoins();
            while (index < criteria.Joins.Count)
            {
                CriteriaImpl.JoinEntry join = criteria.Joins[index];
                if (join.Criteria.EntityName != null)
                {
                    EntityPersister joinPersister = factory.GetPersister(join.Criteria.EntityName);
                    SqlString conditionSqlString = ExpressionSqlAdapterManager.ToSqlString(factory, join.Condition.Criteria, SqlOptions.Empty, join.Condition.Expression);
                    joinFragment.AddJoin(join.JoinType, joinPersister.TableName, join.Criteria.Alias, conditionSqlString);
                }
                else
                {
                    Subcriteria subcriteria = (Subcriteria) join.Criteria;
                    SqlString inbuiltSqlString = ((CriteriaImpl) subcriteria.InbuiltCriteria).GetSqlStringOfList(true);
                    SqlString conditionSqlString = ExpressionSqlAdapterManager.ToSqlString(factory, join.Condition.Criteria, SqlOptions.Empty, join.Condition.Expression);
                    joinFragment.AddJoin(join.JoinType, inbuiltSqlString, join.Criteria.Alias, conditionSqlString);
                }
                index++;
            }
        }

        /// <summary>
        /// 组装选择列表片段
        /// </summary>
        /// <param name="factory"></param>
        private void CreateSelectClause(DaoFactoryImpl factory)
        {
            distribution = new ResultDistribution();

            foreach (ExpressionEntry entry in criteria.SelectList)
            {
                Expression entryExpression = criteria.ReduceEvaluated ? entry.ReduceEvaluated : entry.Expression;
                distribution.Add(entryExpression, factory, entry.Criteria, entry.Alias, entry.DataType, sqlOptionsForValue);
            }

            if (criteria.IsDistinct)
            {
                // 如果指定了 SELECT DISTINCT，那么 ORDER BY 子句中的项就必须出现在选择列表中。
                foreach (Order order in criteria.Orders)
                {
                    if (EntityVariable.HasJoin(criteria, order.Expression))
                    {
                        distribution.Add(order.Expression, factory, criteria, criteria.GenerateSelectAlias(), ExpressionSqlAdapterManager.GetDataType(factory, criteria, order.Expression), sqlOptionsForValue);
                    }
                }
            }

            selectClause = distribution.ToSqlString(factory, sqlOptionsForValue);

            // 标识字段构成的选择列表
            string sourcePrefix = criteria.ExpressionContext.Resource.Queriables.First().GetAliasOrGlobalName(criteria.ExpressionContext.Resource);
            if (Persister.HasIdentifier)
            {
                Expression idExpression = Persister.Entity.IdField.ToExpression(sourcePrefix, null);
                identifierSelectClause = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, sqlOptionsForValue, idExpression);
                anyShortDataItemSelectClause = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, sqlOptionsForValue, idExpression);
                anyShortField = Persister.Entity.IdField;
            }
            else
            {
                // 任意短数据字段构成的选择列表
                foreach (EntityField field in Persister.Entity.Fields)
                {
                    if (!Persister.IsBlob(field))
                    {
                        anyShortDataItemSelectClause = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, sqlOptionsForValue, field.ToExpression(sourcePrefix, null));
                        anyShortField = field;
                        break;
                    }
                }
            }

            if (anyShortDataItemSelectClause == null)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaLoader_NeedShortDataItem, Persister.Entity.Brief));
            }
        }

        /// <summary>
        /// 判断有没有False表达式，这样可以提高查询效率（False表达式必然查询结果为空，可以忽略其他表达式）
        /// </summary>
        /// <returns></returns>
        private ExpressionEntry GetFalseExpressionEntryInCondition()
        {
            foreach (ExpressionEntry expressionEntry in criteria.Expressions)
            {
                Expression expression = criteria.ReduceEvaluated ? expressionEntry.ReduceEvaluated : expressionEntry.Expression;
                if (expression is FalseExpression)
                {
                    return expressionEntry;
                }
            }
            return null;
        }

        /// <summary>
        /// 组装条件片断
        /// </summary>
        /// <param name="factory"></param>
        private void CreateConditionClause(DaoFactoryImpl factory)
        {
            SqlStringBuilder builder = new SqlStringBuilder(10);

            // 预先判断有没有False表达式，这样可以提高查询效率
            if (falseExpressionEntryInCondition != null)
            {
                // 恒假条件必须生成合法的恒假谓词，不能输出布尔参数（SQL Server 会把作为条件的参数判为非布尔类型）
                condition = new SqlString("1=0");
                return;
            }

            bool first = true;
            foreach (ExpressionEntry expressionEntry in criteria.Expressions)
            {
                Expression expression = criteria.ReduceEvaluated ? expressionEntry.ReduceEvaluated : expressionEntry.Expression;

                if (expression is TrueExpression)
                {
                    // 忽略TrueExpresson
                    continue;
                }

                SqlString sqlString = ExpressionSqlAdapterManager.ToSqlString(factory, expressionEntry.Criteria, sqlOptionsForCondition, expression);

                if (sqlString == null || sqlString.IsEmpty)
                {
                    continue;
                }

                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(" AND ");
                }

                builder.Add(SqlString.OpenParen).Add(sqlString).Add(SqlString.ClosedParen);
            }
            condition = builder.ToSqlString();
        }

        /// <summary>
        /// 组装 GroupBy片断
        /// </summary>
        /// <param name="factory"></param>
        private void CreateGroupByClause(DaoFactoryImpl factory)
        {
            GroupByFragment fragment = new GroupByFragment();
            IRunningContext runningContext = criteria.Dao.RunningContext;
            foreach (ExpressionEntry entry in criteria.GroupBys)
            {
                fragment.Add(runningContext, factory, entry.Criteria, criteria.ReduceEvaluated ? entry.ReduceEvaluated : entry.Expression, sqlOptionsForValue);
            }

            groupBy = fragment.ToSqlString();
        }

        /// <summary>
        /// 组装 Orderby 片断
        /// </summary>
        /// <param name="factory"></param>
        private void CreateOrderByClause(DaoFactoryImpl factory)
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            // 随机排序
            if (criteria.IsRandomOrder)
            {
                orderBy = factory.Driver.GetRandomOrderSqlString();
                return;
            }

            IEnumerable orders = criteria.Orders;

            bool first = true;
            foreach (Order order in orders)
            {
                SqlString orderSqlString = OrderSqlUtil.ToSqlString(order, factory, criteria, sqlOptionsForValue);
                if (orderSqlString.IsEmpty)
                {
                    continue;
                }

                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }
                builder.Add(orderSqlString);
            }

            // 没有任何排序，且需要用到Offset类语句时，应确保至少含有一个排序条件
            if (first && criteria.MaxResults > 0)
            {
                builder.Add(OrderSqlUtil.ToSqlString(Order.Asc(anyShortField.ToExpression()), factory, criteria, sqlOptionsForValue));
            }

            orderBy = builder.ToSqlString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected override string PrimaryTableAlias
        {
            get { return criteria.Alias; }
        }

        /// <summary>
        /// 获取查询的SQL语句
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <returns></returns>
        public SqlString GetSqlOfSelectStatement(DaoImpl daoImpl)
        {
            return GetSqlOfSelectStatement(daoImpl, true, null);
        }

        /// <summary>
        /// 获取查询的SQL语句
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="includeSelectClause"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public SqlString GetSqlOfSelectStatement(DaoImpl daoImpl, bool includeSelectClause, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            RenderStatement(daoImpl,
                                 includeSelectClause ? selectClause : null,
                                 condition,
                                 joinFragment,
                                 groupBy,
                                 orderBy,
                                 criteria.IsDistinct,
                                 sqlOptionsForCondition,
                                 false,
                                 viewCriteriaCreated);
            return SqlString;
        }

        /// <summary>
        /// 获取不带有FROM查询的SQL语句
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public SqlString GetSqlOfSelectWithoutFrom(DaoImpl daoImpl, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            RenderStatement(daoImpl, null, afterFrom, condition, joinFragment, groupBy, orderBy, forClause, criteria.IsDistinct, sqlOptionsForCondition, true, viewCriteriaCreated);
            return SqlString;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlSelectBuilder"></param>
        /// <param name="daoImpl"></param>
        /// <param name="options"></param>
        /// <param name="viewCriteriaCreated"></param>
        protected override void SetFromClause(DaoImpl daoImpl, SqlStringOfSelectBuilder sqlSelectBuilder, SqlOptions options, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            if (criteria.InbuiltCriteria != null)
            {
                sqlSelectBuilder.SetFromClause(new SqlString(SqlString.OpenParen)
                                                             .Append(criteria.InbuiltCriteria.GetSqlStringOfList(true, false))
                                                             .Append(SqlString.ClosedParen)
                                                             .Append(SqlString.WHITESPACE)
                                                             .Append(PrimaryTableAlias));
            }
            else
            {
                // 这里考虑使用临时表的情况
                SchemaTable temporaryTable;
                if (!String.IsNullOrEmpty(criteria.TemporaryTableName) && daoImpl.TryGetTemporary(criteria.TemporaryTableName, out temporaryTable))
                {
                    string alias = sqlOptionsForCondition.DisableTableAlias ? null : PrimaryTableAlias;
                    string tableName = ((DaoImpl) criteria.Dao).Factory.Driver.GetTableNameSql(temporaryTable);
                    if (String.IsNullOrEmpty(alias))
                    {
                        sqlSelectBuilder.SetFromClause(tableName);
                    }
                    else
                    {
                        sqlSelectBuilder.SetFromClause(new SqlString(tableName, SqlString.WHITESPACE, alias));
                    }
                }
                else
                {
                    base.SetFromClause(daoImpl, sqlSelectBuilder, sqlOptionsForCondition, viewCriteriaCreated);
                }
            }
        }

        /// <summary>
        /// 将所有参数加入到命令
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        public void AddParameters(IRunningContext runningContext, DaoImpl dao, IDbCommand command)
        {
            QueryParameters qp = CreateQueryParameters(dao, true);
            AddParameters(command, qp, dao);
        }

        #region 进行查询

        #region 列表

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal List<Edata> List(DaoImpl daoImpl, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            RenderStatement(daoImpl, selectClause, afterFrom, condition, joinFragment, groupBy, orderBy, forClause, criteria.IsDistinct, sqlOptionsForCondition, false, viewCriteriaCreated);
            QueryParameters queryParameters = CreateQueryParameters(daoImpl, true, viewCriteriaCreated);
            CacheHelper cacheHelper = criteria.IsRandomOrder ? null: new CacheHelper(criteria, SqlString, queryParameters);
            return InnerList(daoImpl, cacheHelper, queryParameters, distribution);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="predicate"></param>
        /// <param name="viewCriteriaCreated"></param>
        public void ForEach(DaoImpl daoImpl, Predicate<Edata> predicate, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            RenderStatement(daoImpl, selectClause, afterFrom, condition, joinFragment, groupBy, orderBy,forClause, criteria.IsDistinct, sqlOptionsForCondition, false, viewCriteriaCreated);
            QueryParameters queryParameters = CreateQueryParameters(daoImpl, true, viewCriteriaCreated);
            InnerForEach(daoImpl, queryParameters, distribution, predicate);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="daoImpl"></param>
        /// <returns></returns>
        public SimpleTable Select(DaoImpl daoImpl, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            RenderStatement(daoImpl, selectClause, afterFrom, condition, joinFragment, groupBy, orderBy, forClause, criteria.IsDistinct, sqlOptionsForCondition, false, viewCriteriaCreated);
            QueryParameters queryParameters = CreateQueryParameters(daoImpl, true, viewCriteriaCreated);
            // 暂未实现缓存
            return DoSelect(daoImpl, queryParameters, distribution);
        }

        /// <summary>
        /// 是否存在记录（只取一行，且不生成排序子句）
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <returns></returns>
        public bool Exists(DaoImpl daoImpl)
        {
            Expression selectExpression = new Int32Expression(1);
            SqlString selectClauseOfExists = ExpressionSqlAdapterManager.ToSqlString(
                daoImpl.Factory, criteria, SqlOptions.Empty, selectExpression);

            RenderStatement(
                daoImpl,
                selectClauseOfExists,
                afterFrom,
                condition,
                joinFragment,
                groupBy,
                null,
                null,
                criteria.IsDistinct,
                sqlOptionsForCondition,
                false,
                null);

            ParameterOptions options = new ParameterOptions();
            options.IncludeOrderBy = false;
            options.IncludeRowSelection = true;
            options.IncludeSelectList = true;

            QueryParameters queryParameters = CreateQueryParameters(
                daoImpl, options, null, new Expression[] { selectExpression });
            CacheHelper cacheHelper = criteria.IsRandomOrder
                ? null
                : new CacheHelper(criteria, SqlString, queryParameters);
            return DoExecuteScalar(daoImpl, cacheHelper, queryParameters) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="expression"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        public List<T> ExecuteScalars<T>(DaoImpl daoImpl, Expression expression, bool includeNull)
        {
            SqlString _selectClause = ExpressionSqlAdapterManager.ToSqlString(daoImpl.Factory, criteria, SqlOptions.Empty, expression);
            RenderStatement(daoImpl, _selectClause, afterFrom, condition, joinFragment, groupBy, orderBy, forClause, criteria.IsDistinct, sqlOptionsForCondition, false, null);
            QueryParameters qp = CreateQueryParameters(daoImpl, true);
            CacheHelper cacheHelper = criteria.IsRandomOrder ? null : new CacheHelper(criteria, SqlString, qp);
            return DoScalars<T>(daoImpl, cacheHelper, qp, includeNull);
        }

        /// <summary>
        /// 获取结果总数
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <returns></returns>
        public int Count(DaoImpl daoImpl)
        {
            return Count(daoImpl, null);
        }

        /// <summary>
        /// 获取结果总数
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public int Count(DaoImpl daoImpl, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            ParameterOptions options = new ParameterOptions();
            options.IncludeOrderBy = false;
            options.IncludeRowSelection = false;
            if (criteria.GroupByCount == 0 && (!criteria.IsDistinct || (criteria.SelectList.IsEmpty && identifierSelectClause != null)))
            {
                // 当没有分组项
                // 且 不排除重复数据
                //     或者 没有特殊指定选择集 且 有唯一标识
                RenderCountStatement(daoImpl, identifierSelectClause ?? anyShortDataItemSelectClause, condition, joinFragment, groupBy, null, criteria.IsDistinct, sqlOptionsForCondition, viewCriteriaCreated);
                options.IncludeSelectList = false;
            }
            else
            {
                RenderCountStatement(daoImpl, selectClause, condition, joinFragment, groupBy, null, criteria.IsDistinct, sqlOptionsForCondition, viewCriteriaCreated);
                options.IncludeRowSelection = true;
            }
            QueryParameters qp = CreateQueryParameters(daoImpl, false, viewCriteriaCreated);
            object result = DoExecuteScalar(daoImpl, criteria.IsRandomOrder ? null : new CacheHelper(criteria, SqlString, qp), qp);
            if (result == null)
            {
                return 0;
            }
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object ExecuteScalar(DaoImpl daoImpl, Expression expression)
        {
            // 聚合表达式不应该有OrderBy子句
            bool hasAggregation = DataExpression.CheckAggregation(expression);
            RenderStatement(daoImpl,
                                 ExpressionSqlAdapterManager.ToSqlString(daoImpl.Factory, criteria, sqlOptionsForValue, expression),
                                 condition,
                                 joinFragment,
                                 groupBy,
                                 hasAggregation ? null : orderBy,
                                 criteria.IsDistinct,
                                 sqlOptionsForCondition,
                                 false,
                                 null);
            // 这里应考虑 expression 的参数问题，同值的参数应作为一个参数处理
            QueryParameters queryParameters = CreateQueryParameters(daoImpl, false, null, new Expression[] { expression });
            return DoExecuteScalar(daoImpl, criteria.IsRandomOrder ? null : new CacheHelper(criteria, SqlString, queryParameters), queryParameters);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public object[] ExecuteScalar(DaoImpl daoImpl, Expression[] expressions)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.AssertIsNotNull(expressions);
            Debug.Assert(expressions.Length > 0);
#endif

            bool hasAggregation = false;
            SqlString[] selectClauses = new SqlString[expressions.Length];
            for (int i = 0; i < expressions.Length; i++)
            {
                Expression expression = expressions[i];
                // 必须传与单表达式版本一致的 SqlOptions：变量转 SQL 时会读 DisableTableAlias，
                // 传 null 会在“按查询量处理”的分支直接 NullReferenceException。
                selectClauses[i] = ExpressionSqlAdapterManager.ToSqlString(daoImpl.Factory, criteria, sqlOptionsForValue, expression);
                if (!hasAggregation && DataExpression.CheckAggregation(expression))
                {
                    hasAggregation = true;
                }
            }

            // 多个标量是同一 SELECT 的多列，列之间必须用逗号分隔（SqlStringBuilder.Add 不会自动加分隔符）
            SqlString selectClause = new SqlStringBuilder()
                .Add(selectClauses, null, ",", null, false)
                .ToSqlString();

            // 聚合表达式不应该有OrderBy子句
            RenderStatement(daoImpl,
                                 selectClause,
                                 condition,
                                 joinFragment,
                                 groupBy,
                                 hasAggregation ? null : orderBy,
                                 criteria.IsDistinct,
                                 sqlOptionsForCondition,
                                 false,
                                 null);

            // 这里应考虑 expression 的参数问题，同值的参数应作为一个参数处理
            QueryParameters queryParameters = CreateQueryParameters(daoImpl, false, null, expressions);
            // 与单表达式 ExecuteScalar 一样缓存；多值缓存由 CacheHelper.SetScalars/GetScalars 处理。
            return DoExecuteScalarArray(daoImpl, criteria.IsRandomOrder ? null : new CacheHelper(criteria, SqlString, queryParameters), queryParameters);
        }

        #endregion

        #region 建立查询参数对象

        /// <summary>
        /// 建立查询参数对象
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="includeRowSelection">是否包含行选择</param>
        /// <returns></returns>
        internal QueryParameters CreateQueryParameters(DaoImpl daoImpl, bool includeRowSelection)
        {
            return CreateQueryParameters(daoImpl, includeRowSelection, null);
        }

        /// <summary>
        /// 建立查询参数对象
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="includeRowSelection">是否包含行选择</param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="valueExpressions">标量查询的临时表达式（替代选择列表参与参数收集）</param>
        /// <returns></returns>
        internal QueryParameters CreateQueryParameters(DaoImpl daoImpl, bool includeRowSelection, Action<IDao, ICriteria> viewCriteriaCreated = null, IList<Expression> valueExpressions = null)
        {
            ParameterOptions options = new ParameterOptions();
            options.IncludeOrderBy = true;
            options.IncludeRowSelection = includeRowSelection;
            options.IncludeSelectList = true;

            return CreateQueryParameters(daoImpl, options, viewCriteriaCreated, valueExpressions);
        }

        /// <summary>
        /// 建立查询参数对象
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="options">是否包含行选择</param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="valueExpressions">标量查询的临时表达式（替代选择列表参与参数收集）</param>
        /// <returns></returns>
        private QueryParameters CreateQueryParameters(DaoImpl daoImpl, ParameterOptions options, Action<IDao, ICriteria> viewCriteriaCreated, IList<Expression> valueExpressions = null)
        {
#if DEBUG
            Debug.AssertIsNotNull(options);
#endif

            ArrayList types = new ArrayList();
            ArrayList values = new ArrayList();

            // 注意顺序问题：SelectList -> 条件 -> GroupBy -> OrderBy -> 连接子句

            // SelectList
            if (options.IncludeSelectList)
            {
                if (valueExpressions != null)
                {
                    // 标量查询用临时表达式替代选择列表，参数必须从这些表达式本身收集：
                    // 否则表达式里的常量（如 sum(Size) / 1.13）生成 @p0 后没有对应参数值。
                    foreach (Expression expression in valueExpressions)
                    {
                        ICollection<TypedValue> tvs = ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, criteria, SqlOptions.Empty, expression);
                        foreach (TypedValue tv in tvs)
                        {
                            types.Add(tv.Type);
                            values.Add(tv.Value);
                        }
                    }
                }
                else
                {
                    foreach (ExpressionEntry expressionEntry in criteria.SelectList)
                    {
                        ICollection<TypedValue> tvs = ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, expressionEntry.Criteria, SqlOptions.Empty, criteria.ReduceEvaluated ? expressionEntry.ReduceEvaluated : expressionEntry.Expression);
                        foreach (TypedValue tv in tvs)
                        {
                            types.Add(tv.Type);
                            values.Add(tv.Value);
                        }
                    }
                }
            }

            if (criteria.InbuiltCriteria != null)
            {
                // 处理内嵌查询
                QueryParameters qps = daoImpl.CreateParameters(criteria.InbuiltCriteria, true);
                for (int i = 0; i < qps.PositionalParameterTypes.Length; i++)
                {
                    types.Add(qps.PositionalParameterTypes[i]);
                    values.Add(qps.PostitionalParameterValues[i]);
                }
            }
            else
            {
                // From语句可能是个内嵌的Criteria，也需要进行参数处理
                // 处理视图的情况
                if (Persister.Entity.IsView)
                {
                    CriteriaImpl viewCriteria = Persister.GetViewCriteria(daoImpl, viewCriteriaCreated);
                    QueryParameters queryParameters = daoImpl.CreateParameters(viewCriteria, true);
                    for (int i = 0; i < queryParameters.PositionalParameterTypes.Length; i++)
                    {
                        types.Add(queryParameters.PositionalParameterTypes[i]);
                        values.Add(queryParameters.PostitionalParameterValues[i]);
                    }
                }
            }

            // Join
            foreach (CriteriaImpl.JoinEntry joinEntry in criteria.Joins)
            {
                if (joinEntry.Criteria.InbuiltCriteria != null)
                {
                    QueryParameters queryParameters = daoImpl.CreateParameters((CriteriaImpl) joinEntry.Criteria.InbuiltCriteria, true);
                    for (int i = 0; i < queryParameters.PositionalParameterTypes.Length; i++)
                    {
                        types.Add(queryParameters.PositionalParameterTypes[i]);
                        values.Add(queryParameters.PostitionalParameterValues[i]);
                    }
                }

                foreach (TypedValue tv in ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, joinEntry.Condition.Criteria, SqlOptions.Empty, joinEntry.Condition.Expression))
                {
                    types.Add(tv.Type);
                    values.Add(tv.Value);
                }
            }

            // Where
            if (falseExpressionEntryInCondition == null)
            {
                foreach (ExpressionEntry expressionEntry in criteria.Expressions)
                {
                    Expression expression = criteria.ReduceEvaluated ? expressionEntry.ReduceEvaluated : expressionEntry.Expression;
                    if (expression is TrueExpression)
                    {
                        continue;
                    }

                    foreach (TypedValue tv in ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, expressionEntry.Criteria, SqlOptions.Empty, expression))
                    {
                        types.Add(tv.Type);
                        values.Add(tv.Value);
                    }
                }
            }
            // 恒假条件使用 1=0 且不产生参数，其他条件表达式也不会出现在 SQL 中，无需收集参数

            // Group By
            foreach (ExpressionEntry expressionEntry in criteria.GroupBys)
            {
                ICollection<TypedValue> tvs = ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, criteria, SqlOptions.Empty, criteria.ReduceEvaluated ? expressionEntry.ReduceEvaluated : expressionEntry.Expression);
                foreach (TypedValue tv in tvs)
                {
                    types.Add(tv.Type);
                    values.Add(tv.Value);
                }
            }

            // Order By
            if (options.IncludeOrderBy)
            {
                foreach (Order order in criteria.Orders)
                {
                    ICollection<TypedValue> tvs = ExpressionSqlAdapterManager.GetTypedValues(daoImpl.Factory, criteria, SqlOptions.Empty, criteria.ReduceEvaluated ? order.ReduceEvaluated : order.Expression);
                    foreach (TypedValue tv in tvs)
                    {
                        types.Add(tv.Type);
                        values.Add(tv.Value);
                    }
                }
            }

            DataType[] dataTypes = (DataType[]) types.ToArray(typeof (DataType));
            object[] valueArray = values.ToArray();

            RowSelection selection = null;
            if (options.IncludeRowSelection)
            {
                selection = new RowSelection();
                selection.First = criteria.FirstResult;
                selection.Size = criteria.MaxResults;
                selection.Timeout = criteria.Timeout;
            }

            return new QueryParameters(dataTypes, valueArray, selection);
        }

        #endregion

        #region 内嵌类 - 缓存帮助器

        private sealed class CacheHelper : ILoaderCacheHelper
        {
            private readonly DataCache dataCache;
            private readonly CriteriaImpl criteria;
            private readonly string sqlString;
            private readonly string cacheKey;
            private long epochEdatas;
            private long epochScalars;
            private long epochScalar;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="criteria"></param>
            private CacheHelper(CriteriaImpl criteria)
            {
                this.criteria = criteria;
                dataCache = ((DaoImpl)(criteria.Dao)).Cache;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="criteria"></param>
            /// <param name="sqlString"></param>
            /// <param name="parameters"></param>
            public CacheHelper(CriteriaImpl criteria, SqlString sqlString, QueryParameters parameters)
                : this(criteria)
            {
                this.sqlString = sqlString.ToString();
                string sqlAndParamsHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.Base64UrlSafe, BuildSqlAndParameters(this.sqlString, parameters));
                cacheKey = $"{criteria.EntityName??criteria.InbuiltCriteria?.EntityName},{sqlAndParamsHash}";
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public List<Edata> GetEdatas()
            {
                List<Edata> value;
                if (dataCache.Criteria.TryGet(cacheKey, out value, out epochEdatas))
                {
                    Logger.DebugFormat("Hit criteria cache: {0}.", sqlString);
                    return value;
                }
                return null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public object[] GetScalars()
            {
                object[] value;
                if (dataCache.Scalars.TryGet(cacheKey, out value, out epochScalars))
                {
                    Logger.DebugFormat("Hit Scalars cache: {0}.", sqlString);
                    return value;
                }
                return null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public object GetScalar()
            {
                object value;
                if (dataCache.Scalar.TryGet(cacheKey, out value, out epochScalar))
                {
                    Logger.DebugFormat("Hit Scalar cache: {0}.", sqlString);
                    return value;
                }
                return null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            public void SetEdatas(List<Edata> value)
            {
                dataCache.Criteria.Set(criteria.DaoImpl.Transaction, cacheKey, value, criteria.GetEntitySns(), epochEdatas);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            public void SetScalars(object[] value)
            {
                dataCache.Scalars.Set(criteria.DaoImpl.Transaction, cacheKey, value, criteria.GetEntitySns(), epochScalars);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            public void SetScalars<T>(T[] value)
            {
                dataCache.Scalars.Set(criteria.DaoImpl.Transaction, cacheKey, CUtil.Convert(value, item => (object)item).ToArray(), criteria.GetEntitySns(), epochScalars);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            public void SetScalar(object value)
            {
                dataCache.Scalar.Set(criteria.DaoImpl.Transaction, cacheKey, value, criteria.GetEntitySns(), epochScalar);
            }

            /// <summary>
            /// 创建Sql
            /// </summary>
            /// <param name="sqlString"></param>
            /// <param name="queryParameters"></param>
            /// <returns></returns>
            private static string BuildSqlAndParameters(string sqlString, QueryParameters queryParameters)
            {
                StringBuilder builder = new StringBuilder()
                    .Append(sqlString);

                if (queryParameters != null)
                {
                    builder.AppendLine().Append(SqlString.CommaSpace).Append(queryParameters.Inspect());
                }

                return builder.ToString();
            }
        }

        #endregion
    }
}
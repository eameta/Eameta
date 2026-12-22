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
using Ea.Data.Expressive;
using Ea.Data.Properties;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 实现接口ICriteria
    /// </summary>
    internal sealed class CriteriaImpl : ICriteria
    {
        private readonly string entityName;
        private readonly int entitySn;
        private string temporaryTableName;
        private readonly CriteriaImpl inbuiltCriteria;
        [NonSerialized] private DaoImpl daoImpl;

        private bool hasRadiantJoin;
        private bool isNothing;

        private readonly SelectList selectList;

        private readonly List<ExpressionEntry> expressions = new List<ExpressionEntry>();

        private readonly IList<Order> orders = new List<Order>();
        private readonly Dictionary<string, Order> key2Orders = new Dictionary<string, Order>();

        private readonly List<JoinEntry> joins = new List<JoinEntry>();
        private readonly Dictionary<string, JoinEntry> key2Joins = new Dictionary<string, JoinEntry>();
        private bool joinOrdered;

        private readonly List<ExpressionEntry> groupBys = new List<ExpressionEntry>();

        private readonly Hashtable parameters = new Hashtable();

        private int maxResults = RowSelection.NoValue;
        private int firstResult;
        private int timeout = RowSelection.NoValue;

        private int joinAliasCounter;
        private int joinKeyCounter;
        private bool forceDistinct;
        private bool isDistinctIfRadiant;

        private int selectAliasCounter;
        private readonly ExpressionContext expressionContext;
        private ICriteriaConverging converging;
        private bool includeLob;

        // 是否进行估值化简
        private bool reduceEvaluation = true;

        // 是否已对表达式进行了提前估值
        private bool reduceEvaluated;
        private Hashtable items;

        #region 构造函数

        /// <summary>
        /// 实现接口ICriteria
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="entityName"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">选择项是否包含长数据</param>
        internal CriteriaImpl(DaoImpl daoImpl, string entityName, string temporaryTableName, bool includeLob)
            : this(daoImpl, BuildExpressionResource(daoImpl.RunningContext, daoImpl.EntityConfigurator, entityName), temporaryTableName, includeLob)
        {
        }

        /// <summary>
        /// 实现接口ICriteria
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="expressionResource"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">选择项是否包含长数据</param>
        internal CriteriaImpl(DaoImpl daoImpl, ExpressionResource expressionResource, string temporaryTableName, bool includeLob)
            : this(daoImpl)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.AssertIsNotNull(expressionResource);
#endif
            var queriables = expressionResource.Queriables;
            // 包装一层，便于查询时增加数据源（如：Join表）
            expressionResource = new ExpressionResource(expressionResource);

            DataItemResource dir = queriables.First();
            entityName = dir.GetSpec<Entity>().Name;
            entitySn = daoImpl.EntityConfigurator.Get(entityName).Sn;

            this.temporaryTableName = temporaryTableName;
            this.includeLob = includeLob;

            foreach (string sourcePrefix in queriables.SourcePrefixes)
            {
                expressionResource.Queriables.Set(sourcePrefix);
            }
            expressionResource.Initialize(daoImpl.RunningContext);
            expressionContext = ExpressionContext.Create(daoImpl.RunningContext, expressionResource);
        }

        /// <summary>
        /// 实现接口ICriteria
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="expressionContext"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">选择项是否包含长数据</param>
        internal CriteriaImpl(DaoImpl daoImpl, ExpressionContext expressionContext, string temporaryTableName, bool includeLob)
            : this(daoImpl)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
            Debug.AssertIsNotNull(expressionContext);
#endif
            var queriables = expressionContext.Resource.Queriables;
            // 包装一层，便于查询时增加数据源（如：Join表）
            ExpressionResource expressionResource = new ExpressionResource(expressionContext.Resource);

            DataItemResource dir = queriables.First();
            entityName = dir.GetSpec<Entity>().Name;
            entitySn = daoImpl.EntityConfigurator.Get(entityName).Sn;

            this.temporaryTableName = temporaryTableName;
            this.includeLob = includeLob;

            foreach (string sourcePrefix in queriables.SourcePrefixes)
            {
                expressionResource.Queriables.Set(sourcePrefix);
            }
            this.expressionContext = new ExpressionContext(expressionContext, expressionResource);
        }

        /// <summary>
        /// 实现接口ICriteria
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="inbuiltCriteria">内嵌查询接口</param>
        public CriteriaImpl(DaoImpl daoImpl, CriteriaImpl inbuiltCriteria)
            : this(daoImpl)
        {
            this.inbuiltCriteria = inbuiltCriteria;
            Entity entity = daoImpl.Factory.EntityConfigurator.Get(inbuiltCriteria.EntityName);

            // 构建匹配内嵌查询的表达式资源
            ExpressionResource expressionResource = new ExpressionResource(inbuiltCriteria.ExpressionContext.Resource);

            EntityExpressionResourceProvider expressionResourceProvider = new EntityExpressionResourceProvider(Comb.Empty, string.Empty, entity, string.Empty);
            expressionResource.Providers.Add(expressionResourceProvider);
            expressionResource.Queriables.Set(string.Empty);

            expressionContext = new ExpressionContext(inbuiltCriteria.ExpressionContext, expressionResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        private CriteriaImpl(DaoImpl daoImpl)
        {
#if DEBUG
            Debug.AssertIsNotNull(daoImpl);
#endif

            this.daoImpl = daoImpl;
            selectList = new SelectList(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private static ExpressionResource BuildExpressionResource(IRunningContext runningContext, EntityConfigurator entityConfigurator, string entityName)
        {
            ExpressionResource expressionResource = new ExpressionResource();
            expressionResource.Providers.Add(new SystemParameterExpressionResourceProvider().Initialize(runningContext));
            Entity entity = entityConfigurator.Get(entityName);
            EntityExpressionResourceProvider expressionResourceProvider = new EntityExpressionResourceProvider(Comb.Empty, string.Empty, entity, string.Empty);
            expressionResource.Providers.Add(expressionResourceProvider);
            expressionResource.Queriables.Set(string.Empty);
            return expressionResource;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public bool HasRadiantJoin
        {
            get { return hasRadiantJoin; }
        }

        /// <summary>
        /// 检查表达式中是否含有发散型数据关联
        /// </summary>
        /// <param name="expression"></param>
        private void CheckRadiantJoin(Expression expression)
        {
            CheckRadiantJoin(this, expression);
        }

        /// <summary>
        /// 检查表达式中是否含有发散型数据关联
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        private void CheckRadiantJoin(ICriteria criteria, Expression expression)
        {
            if (hasRadiantJoin || expression == null)
            {
                return;
            }
            hasRadiantJoin = EntityVariable.IsRadiant(criteria, expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Alias
        {
            get { return "t_0"; }
        }

        /// <summary>
        /// 验证是否存在指定的Alias
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        internal void ValidateAlias(string alias)
        {
            if (Alias == alias)
            {
                return;
            }

            foreach (JoinEntry join in Joins)
            {
                if (join.Alias == alias)
                {
                    return;
                }
            }

            throw new QueryException(String.Format("表别名“{0}”在查询接口中不存在。", alias));
        }

        /// <summary>
        /// 获取别名对应的实体名
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        internal string GetEntityNameByAlias(string alias)
        {
            if (Alias == alias)
            {
                return EntityName;
            }

            foreach (JoinEntry join in Joins)
            {
                if (join.Alias == alias)
                {
                    return join.Criteria.EntityName;
                }
            }

            throw new QueryException(String.Format("找不到别名“{0}”对应的实体。", alias));
        }

        #region 数据源前缀相关方法

        /// <summary>
        /// 生成Join子句的数据源前缀
        /// </summary>
        /// <returns></returns>
        public string GenerateSourcePrefix()
        {
            const int max = 1000;
            while (joinKeyCounter < max)
            {
                // 加前缀避免重复
                string result = string.Concat("txsabc", SqlString.Underscore, joinKeyCounter++);
                if (!key2Joins.ContainsKey(result))
                {
                    return result;
                }
            }
            throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_GenerateSourcePrefixOverflow, max));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public IDao Dao
        {
            get { return DaoImpl; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal DaoImpl DaoImpl
        {
            get
            {
                if (daoImpl == null)
                {
                    throw new QueryException(Resources.Ex_Ea_Data_Engine_CriteriaImpl_DaoNotAssigned);
                }
                return daoImpl;
            }
        }

        /// <summary>
        /// 临时表名称（为空表示不使用临时表）
        /// </summary>
        public string TemporaryTableName
        {
            get { return temporaryTableName; }
        }

        /// <summary>
        /// 设置临时表名称
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public ICriteria SetTemporaryTable(string tableName)
        {
            temporaryTableName = tableName;
            return this;
        }

        /// <summary>
        /// 禁用查询接口，本操作会断开查询接口的数据库连接
        /// </summary>
        /// <returns></returns>
        public ICriteria Disable()
        {
            if (inbuiltCriteria != null)
            {
                inbuiltCriteria.Disable();
            }

            foreach (JoinEntry joinEntry in Joins)
            {
                ((Subcriteria) joinEntry.Criteria).Disable();
            }

            daoImpl = null;
            return this;
        }

        /// <summary>
        /// 启用查询接口
        /// </summary>
        /// <param name="dao"></param>
        public ICriteria Enable(IDao dao)
        {
            ArgumentValidation.CheckNull(nameof(dao), dao);

            // 内嵌查询接口
            if (inbuiltCriteria != null)
            {
                inbuiltCriteria.Enable(dao);
            }

            // 连接子句
            foreach (JoinEntry joinEntry in Joins)
            {
                ((Subcriteria) joinEntry.Criteria).Enable(dao);
            }

            if (expressionContext != null)
            {
                /*
                if ( expressionContext is IRunningContextInitializable )
                {
                    ( (IRunningContextInitializable)expressionContext ).Initialize( daoImpl.RunningContext );
                }
                 */
            }

            daoImpl = (DaoImpl) dao;
            return this;
        }

        /// <summary>
        /// 设置或取消设置查询接口为空查询（即没有任何结果的查询）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria Nothing(bool value)
        {
            isNothing = value;
            return this;
        }

        /// <summary>
        /// 是否是空查询
        /// </summary>
        public bool IsNothing
        {
            get { return isNothing; }
        }

        /// <summary>
        /// 设置锁定选项
        /// </summary>
        /// <param name="lockOptions"></param>
        /// <returns></returns>
        public ICriteria SetLockOptions(LockOptions lockOptions)
        {
            LockOptions = lockOptions;
            return this;
        }

        /// <summary>
        /// 读取当前锁定选项
        /// </summary>
        public LockOptions LockOptions
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get { return String.Empty; }
        }

        /// <summary>
        /// 表达式上下文
        /// </summary>
        public ExpressionContext ExpressionContext
        {
            get { return expressionContext; }
        }

        /// <summary>
        /// 批量加入变量
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        public ICriteria AddVariables(NameObjectCollection nameValues)
        {
            if (nameValues == null)
            {
                return this;
            }

            foreach (string key in nameValues.Keys)
            {
                ExpressionContext.Parameters.Set(key, nameValues[key]);
            }
            return this;
        }

        /// <summary>
        /// 获取具有指定标识的连接子句的实体获取接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public bool TryGetJoinedCriteria(string sourcePrefix, string joinPrefix, out ICriteria criteria)
        {
            // 特殊处理根数据源的情况，空数据源默认为根数据源的别名，即使根数据源另有别名
            if (string.IsNullOrEmpty(joinPrefix)
                && ExpressionContext.Resource.Queriables.Count == 1
                && string.IsNullOrEmpty(sourcePrefix))
            {
                criteria = this;
                return true;
            }

            string key = VariableName.BuildVariablePrefix(sourcePrefix, joinPrefix);

            JoinEntry joinEntry;
            if (key2Joins.TryGetValue(key, out joinEntry))
            {
                if (joinEntry.Criteria != null)
                {
                    criteria = joinEntry.Criteria;
                    return true;
                }
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_JoinCriteriaIsNull, key));
            }

            if (string.IsNullOrEmpty(joinPrefix) && ExpressionContext.Resource.Queriables.Contains(sourcePrefix))
            {
                criteria = this;
                return true;
            }

            criteria = null;
            return false;
        }

        /// <summary>
        /// 获取数据源前缀对应的数据源查询接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public ICriteria GetSourceCriteria(string sourcePrefix)
        {
            if (String.IsNullOrEmpty(sourcePrefix) || ExpressionContext.Resource.Queriables.Get(String.Empty).GlobalName == sourcePrefix)
            {
                return this;
            }

            JoinEntry joinEntry;
            if (key2Joins.TryGetValue(sourcePrefix, out joinEntry))
            {
                return joinEntry.Criteria;
            }

            throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_NotFoundCriteriaBySourcePrefix, sourcePrefix));
        }

        #region 查询实体名称

        /// <summary>
        /// 查询实体名称
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal CriteriaImpl InbuiltCriteria
        {
            get { return inbuiltCriteria; }
        }

        #endregion

        #region 设置分页和超时参数

        /// <summary>
        /// 
        /// </summary>
        public int MaxResults
        {
            get { return maxResults; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int FirstResult
        {
            get { return firstResult; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Timeout
        {
            get { return timeout; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria SetMaxResults(int value)
        {
            maxResults = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria SetFirstResult(int value)
        {
            firstResult = value;
            return this;
        }

        /// <summary>
        /// 设置是否缺省包含长数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria SetDefaultIncludeLong(bool value)
        {
            includeLob = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria SetTimeout(int value)
        {
            timeout = value;
            return this;
        }

        /// <summary>
        /// 是否含有指定前缀的Join子句
        /// </summary>
        /// <param name="sourcePrefix">数据源前缀</param>
        /// <param name="joinPrefix">关系前缀</param>
        /// <returns></returns>
        public bool ContainsJoin(string sourcePrefix, string joinPrefix)
        {
            string key = VariableName.BuildVariablePrefix(sourcePrefix, joinPrefix);
            return key2Joins.ContainsKey(key);
        }

        #endregion

        #region 设置查询约定

        #region 连接子句

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="joinEntityName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        public ICriteria Join(string joinEntityName, string sourcePrefix, string joinPrefix, Expression condition, out ICriteria joinClauseCriteria)
        {
            ArgumentValidation.CheckNull(nameof(joinEntityName), joinEntityName);

            string key = VariableName.BuildVariablePrefix(sourcePrefix, joinPrefix);
            joinClauseCriteria = new Subcriteria(this, joinEntityName, GenerateJoinAlias(sourcePrefix, joinPrefix), key);
            ExpressionEntry joinCondition = new ExpressionEntry(string.IsNullOrEmpty(sourcePrefix)? this : joinClauseCriteria, condition);
            JoinEntry entry = new JoinEntry(this, (IJoinCriteria) joinClauseCriteria, key, joinCondition, JoinType.None, sourcePrefix, joinPrefix);

            if (!ExpressionContext.Resource.Queriables.ContainsImpl(sourcePrefix))
            {
                DataItemResource dataItemResource = DataItemResource.Create<Edata>(false, Comb.Empty, sourcePrefix, sourcePrefix)
                    .AddSpecs(daoImpl.EntityConfigurator.Get(joinEntityName));
                ExpressionContext.Resource.Queriables.Set(dataItemResource);
            }

            try
            {
                key2Joins.Add(key, entry);
                joins.Add(entry);
            }
            catch (ArgumentException ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_JoinKeyIsExisted, key), ex);
            }
            return this;
        }

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="joinEntityName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        public ICriteria Join(JoinType joinType, string joinEntityName, string sourcePrefix, Expression condition, out ICriteria joinClauseCriteria)
        {
            ArgumentValidation.CheckNull(nameof(joinEntityName), joinEntityName);

            string key = VariableName.BuildVariablePrefix(sourcePrefix, null);
            joinClauseCriteria = new Subcriteria(this, joinEntityName, GenerateJoinAlias(sourcePrefix, null), key);
            ExpressionEntry joinCondition = new ExpressionEntry(this, condition);
            JoinEntry entry = new JoinEntry(this, (IJoinCriteria)joinClauseCriteria, key, joinCondition, joinType, sourcePrefix, null);

            if (!ExpressionContext.Resource.Queriables.ContainsImpl(sourcePrefix))
            {
                DataItemResource dataItemResource = DataItemResource.Create<Edata>(false, Comb.Empty, sourcePrefix, sourcePrefix)
                    .AddSpecs(daoImpl.EntityConfigurator.Get(joinEntityName));
                ExpressionContext.Resource.Queriables.Set(dataItemResource);
            }

            try
            {
                key2Joins.Add(key, entry);
                joins.Add(entry);
            }
            catch (ArgumentException ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_JoinKeyIsExisted, key), ex);
            }
            return this;
        }

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="inbuilt"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        public ICriteria Join(ICriteria inbuilt, string sourcePrefix, string joinPrefix, Expression condition, out ICriteria joinClauseCriteria)
        {
            // TODO: 在加入JOIN子句时，应可以特殊说明是否是发散关系

            string key = VariableName.BuildVariablePrefix(sourcePrefix, joinPrefix);
            joinClauseCriteria = new Subcriteria(this, (CriteriaImpl) inbuilt, GenerateJoinAlias(sourcePrefix, joinPrefix), key);
            JoinEntry entry = new JoinEntry(this, (IJoinCriteria) joinClauseCriteria, key, new ExpressionEntry(this, condition), JoinType.None, sourcePrefix, joinPrefix);
            try
            {
                key2Joins.Add(key, entry);
                joins.Add(entry);
            }
            catch (ArgumentException ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_CriteriaImpl_JoinKeyIsExisted, key), ex);
            }
            return this;
        }

        /// <summary>
        /// 生成连接子表别名
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        private string GenerateJoinAlias(string sourcePrefix, string joinPrefix)
        {
            string key = VariableName.BuildVariablePrefix(sourcePrefix, joinPrefix);
            if (key2Joins.TryGetValue(key, out JoinEntry joinEntry))
            {
                return joinEntry.Alias;
            }
            return string.Concat("x", SqlString.Underscore, key2Joins.Count + 1);
        }

        #endregion

        #region Where 条件

        /// <summary>
        /// 清除全部查询条件
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearCondition()
        {
            expressions.Clear();
            return this;
        }

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria Add(Expression expression)
        {
            return Add(this, expression);
        }

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <param name="ignoreNull">为空时忽略</param>
        /// <returns></returns>
        public ICriteria Add(Expression expression, bool ignoreNull)
        {
            if (Expression.IsNullOrEmpty(expression))
            {
                return this;
            }
            return Add(this, expression);
        }

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="_base"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal ICriteria Add(ICriteria _base, Expression expression)
        {
            if (expression == null)
            {
                throw new ArgumentNullException("expression");
            }

            expressions.Add(new ExpressionEntry(_base, expression));
            CheckRadiantJoin(_base, expression);
            return _base;
        }

        #endregion

        #region 数据选择

        /// <summary>
        /// 添加一个选择
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria AddSelect(Expression expression)
        {
            return AddSelect(this, expression, null, null);
        }

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddSelect(Expression expression, string alias)
        {
            return AddSelect(this, expression, alias, null);
        }

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public ICriteria AddSelect(Expression expression, string alias, DataType dataType)
        {
            return AddSelect(this, expression, alias, dataType);
        }

        /// <summary>
        /// 立即加入当前表的全部字段（在排除长数据时，只加入全部短数据字段）
        /// </summary>
        /// <returns></returns>
        /// <remarks>一般不需要调用本接口，除非有特殊的选择需要加入时，先把当前表的全部字段加入的情况</remarks>
        public ICriteria AddSelect()
        {
            selectList.EnsureInitialized();
            return this;
        }

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="_base"></param>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        internal ICriteria AddSelect(ICriteria _base, Expression expression, string alias, DataType dataType)
        {
            ArgumentValidation.CheckNull("expression", expression);

            selectList.Add(_base, expression, alias, dataType);
            CheckRadiantJoin(expression);
            return _base;
        }

        /// <summary>
        /// 获取Select部分的Sql语句
        /// </summary>
        /// <param name="index"></param>
        /// <param name="sqlOptions"></param>
        /// <returns></returns>
        internal SqlString GetSqlOfSelect(int index, SqlOptions sqlOptions)
        {
            ExpressionEntry entry = selectList[index];
            return ExpressionSqlAdapterManager.ToSqlString(DaoImpl.Factory, this, sqlOptions.AsValue(), entry.Expression);
        }

        /// <summary>
        /// 生成特别的选择别名
        /// </summary>
        /// <returns></returns>
        public string GenerateSelectAlias()
        {
            return String.Format("fs_{0}", selectAliasCounter++);
        }

        /// <summary>
        /// 获取选择的别名
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetSelectAlias(int index)
        {
            return selectList[index].Alias;
        }

        /// <summary>
        /// 清空所有选择
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearSelect()
        {
            selectList.Clear();
            return this;
        }

        #endregion

        #region 参数

        /// <summary>
        /// 加入参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void AddParameter(string name, object value)
        {
            parameters[name] = value;
        }

        /// <summary>
        /// 获取指定参数（找不到时抛出异常）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public object GetParameter(string name)
        {
            object value = parameters[name];
            if (value == null)
            {
                throw new ArgumentOutOfRangeException("name", name, "找不到指定名称的参数");
            }
            return value;
        }

        #endregion

        #region Group By

        /// <summary>
        /// 分组数量
        /// </summary>
        public int GroupByCount
        {
            get { return groupBys.Count; }
        }

        /// <summary>
        /// 清空所有分组
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearGroupBy()
        {
            groupBys.Clear();
            return this;
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy(Expression expression)
        {
            return AddGroupBy(this, expression, null, null, true);
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="addSelect">是否同时添加选择项</param>
        /// <returns></returns>
        public ICriteria AddGroupBy(Expression expression, bool addSelect)
        {
            return AddGroupBy(this, expression, null, null, addSelect);
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy(Expression expression, string alias)
        {
            return AddGroupBy(this, expression, null, alias, true);
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="dataType"></param>
        /// <param name="addSelect"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy(Expression expression, DataType dataType, bool addSelect, string alias)
        {
            return AddGroupBy(this, expression, dataType, alias, addSelect);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_base"></param>
        /// <param name="expression"></param>
        /// <param name="dataType"></param>
        /// <param name="alias"></param>
        /// <param name="addSelect"></param>
        /// <returns></returns>
        internal ICriteria AddGroupBy(ICriteria _base, Expression expression, DataType dataType, string alias, bool addSelect)
        {
            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }

            if (addSelect)
            {
                AddSelect(_base, expression, alias, dataType);
            }
            groupBys.Add(new ExpressionEntry(_base, expression, alias, dataType));
            CheckRadiantJoin(expression);
            return _base;
        }

        #endregion

        #region Order By

        /// <summary>
        /// 
        /// </summary>
        public bool IsRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 清空所有排序
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearOrder()
        {
            orders.Clear();
            key2Orders.Clear();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public ICriteria AddOrder(Order order)
        {
            ArgumentValidation.CheckNull(nameof(order), order);
            string key = order.Expression.ToString();
            if (!key2Orders.ContainsKey(key))
            {
                orders.Add(order);
                key2Orders.Add(order.Expression.ToString(), order);
                CheckRadiantJoin(order.Expression);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public ICriteria AddOrder(OrderCollection orders)
        {
            ArgumentValidation.CheckNull(nameof(orders), orders);
            foreach(Order order in orders)
            {
                AddOrder(order);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public bool ContainsOrder(Expression expression)
        {
            return key2Orders.ContainsKey(expression.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        public int OrdersCount
        {
            get { return key2Orders.Values.Count; }
        }

        #endregion

        #region 消除重复项

        /// <summary>
        /// 消除重复项
        /// </summary>
        /// <returns></returns>
        public ICriteria Distinct()
        {
            return Distinct(true);
        }

        /// <summary>
        /// 消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria Distinct(bool value)
        {
            forceDistinct = value;
            return this;
        }

        /// <summary>
        /// 设置当存在数据发生关系时是否消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria DistinctIfRadiant(bool value)
        {
            isDistinctIfRadiant = value;
            return this;
        }

        #endregion

        #region 是否包含大数据（二进制或文本）

        /// <summary>
        /// 设置是否包含大数据（二进制或文本）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria IncludeLob(bool value)
        {
            includeLob = value;
            return this;
        }

        /// <summary>
        /// 是否包含大数据（二进制或文本），注意：当排除重复项时，必然不能包含大数据
        /// </summary>
        public bool IsIncludeLob
        {
            get { return includeLob && !IsDistinct; }
        }

        #endregion

        #region EntitySn相关方法

        /// <summary>
        /// 获取涉及到的实体名编号（用于缓存的影响分析）
        /// </summary>
        /// <returns></returns>
        internal ICollection<int> GetEntitySns()
        {
            HashSet<int> results = new HashSet<int>();
            AddEntitySns(results);
            return results;
        }

        /// <summary>
        /// 加入涉及到的实体编号集合（用于缓存的影响分析）
        /// </summary>
        /// <param name="results"></param>
        /// <returns></returns>
        internal void AddEntitySns(HashSet<int> results)
        {
            AddEntitySns(results, EntitySn);
            foreach (JoinEntry entry in Joins)
            {
                IJoinCriteria joinCriteria = entry.Criteria;
                if (joinCriteria.InbuiltCriteria != null)
                {
                    ((CriteriaImpl)joinCriteria.InbuiltCriteria).AddEntitySns(results);
                }
                else
                {
                    AddEntitySns(results, joinCriteria.EntitySn);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        /// <param name="entitySn"></param>
        private void AddEntitySns(HashSet<int> results, int entitySn)
        {
            if (entitySn <= 0)
            {
                return;
            }

            Entity entity = daoImpl.EntityConfigurator.Get(entitySn);
            if (entity.IsView)
            {
                results.Add(daoImpl.EntityConfigurator.Get(entity.ViewPrimaryEntityName).Sn);
            }
            else
            {
                results.Add(entity.Sn);
            }
        }

        #endregion

        #endregion

        #region 表达式预估值，用于优化查询效率和避免INNER JOIN造成OR条件失效的错误

        /// <summary>
        /// 是否进行估值化简
        /// </summary>
        internal bool ReduceEvaluation
        {
            get { return reduceEvaluation; }
            set { reduceEvaluation = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal bool ReduceEvaluated
        {
            get { return reduceEvaluated; }
        }

        /// <summary>
        /// 确保表达式预估值完成
        /// </summary>
        internal void EnsureReduceEvaluated()
        {
            if (!reduceEvaluation || reduceEvaluated)
            {
                return;
            }

            ReduceEvaluateExpression();
            reduceEvaluated = true;
        }

        /// <summary>
        /// 化简估值表达式
        /// </summary>
        private void ReduceEvaluateExpression()
        {
            IRunningContext runningContext = Dao.RunningContext;

            // 选择列表
            selectList.ReduceEvaluate(runningContext, expressionContext);

            // 条件表达式
            foreach (ExpressionEntry expressionEntry in expressions)
            {
                expressionEntry.ReduceEvaluate(runningContext, expressionContext);
            }

            // 排序表达式
            foreach (Order order in orders)
            {
                order.ReduceEvaluate(runningContext, expressionContext);
            }

            // 连接子句中的表达式的表达式上下文坐标有变化，所以目前暂不化简估值
            /*
            foreach ( JoinEntry joinEntry in joins )
            {
            }*/

            // 分组表达式
            foreach (ExpressionEntry expressionEntry in groupBys)
            {
                expressionEntry.ReduceEvaluate(runningContext, expressionContext);
            }
        }

        #endregion

        #region 执行查询

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public List<Edata> List()
        {
            return List(null);
        }

        /// <summary>
        /// 返回多条数据，类型为<see cref="Edata"/>
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public List<Edata> List(Action<IDao, ICriteria> viewCriteriaCreated)
        {
            return DaoImpl.BatchFind(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 获取查询结果数据的标识列表
        /// </summary>
        /// <returns></returns>
        public List<Comb> GetIds()
        {
            Expression expression = new VariableExpression(DaoImpl.EntityConfigurator.Get(EntityName).IdField.Name);
            return ExecuteScalars<Comb>(expression, false);
        }

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        public void ForEach(Predicate<Edata> predicate)
        {
            ArgumentValidation.CheckNull(nameof(predicate), predicate);
            DaoImpl.ForEach(this, predicate, null);
        }

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="viewCriteriaCreated"></param>
        public void ForEach(Predicate<Edata> predicate, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            ArgumentValidation.CheckNull(nameof(predicate), predicate);
            DaoImpl.ForEach(this, predicate, null);
        }

        /// <summary>
        /// 获取指定查询表达式结果列表
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        public List<T> ExecuteScalars<T>(Expression expression, bool includeNull)
        {
            return DaoImpl.ExecuteScalars<T>(this, expression, includeNull);
        }

        /// <summary>
        /// 获取列表查询语句
        /// </summary>
        /// <returns></returns>
        public string GetSql()
        {
            return daoImpl.Driver.GetSqlStatmenet(GetSqlStringOfList(true))
                ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata First()
        {
            int originalMaxResults = maxResults;
            maxResults = 1;
            List<Edata> list = List();
            maxResults = originalMaxResults;
            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>
        /// 获取列表查询语句（本方法主要用于嵌套查询）
        /// </summary>
        /// <param name="includeSelectClause"></param>
        /// <returns></returns>
        internal SqlString GetSqlStringOfList(bool includeSelectClause)
        {
            return DaoImpl.GetSqlOfFind(this, includeSelectClause);
        }

        /// <summary>
        /// 获取列表查询语句（本方法主要用于嵌套查询）
        /// </summary>
        /// <param name="includeSelectClause"></param>
        /// <param name="withoutTableAlias">不使用表别名（仅适用于单表查询模式）</param>
        /// <returns></returns>
        internal SqlString GetSqlStringOfList(bool includeSelectClause, bool withoutTableAlias)
        {
            return DaoImpl.GetSqlOfFind(this, includeSelectClause, withoutTableAlias);
        }

        /// <summary>
        /// 获取不包含FROM子句的SELECT查询语句（本方法主要用于嵌套查询）
        /// </summary>
        /// <returns></returns>
        internal SqlString GetSqlStringOfSelectWithoutFrom()
        {
            return DaoImpl.GetSqlOfSelectWithoutFrom(this, true);
        }

        /// <summary>
        /// 将参数加入到指定的查询命令中
        /// </summary>
        /// <param name="command"></param>
        internal void AddParameters(IDbCommand command)
        {
            DaoImpl.AddParameters(command, this);
        }

        /// <summary>
        /// 返回一个唯一值
        /// </summary>
        /// <returns></returns>
        public Edata UniqueResult()
        {
            List<Edata> list = DaoImpl.BatchFind(this);
            if (list.Count == 1)
            {
                return list[0];
            }
            else if (list.Count == 0)
            {
                return null;
            }
            else
            {
                throw new QueryException("查询结果不唯一！");
            }
        }

        /// <summary>
        /// 执行查询
        /// </summary>
        /// <returns></returns>
        public SimpleTable GetSimpleTable()
        {
            return DaoImpl.FindSimpleTable(this);
        }

        /// <summary>
        /// 执行查询
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public SimpleTable GetSimpleTable(Action<IDao, ICriteria> viewCriteriaCreated)
        {
            return DaoImpl.FindSimpleTable(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 执行一个标量查询
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object ExecuteScalar(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            object result = DaoImpl.ExecuteScalar(this, expression);
            return result is DBNull ? null : result;
        }

        /// <summary>
        /// 执行一个标量数组查询
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public object[] ExecuteScalar(params Expression[] expressions)
        {
            ArgumentValidation.CheckNull(nameof(expressions), expressions);

            object[] results = DaoImpl.ExecuteScalar(this, expressions);
            if (results != null)
            {
                for (int i = 0; i < results.Length; i++)
                {
                    if (results[i] is DBNull)
                    {
                        results[i] = null;
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// 常用聚合查询
        /// </summary>
        public ICriteriaConverging Converging
        {
            get
            {
                if (converging == null)
                {
                    converging = new CriteriaConvergingImpl(this);
                }
                return converging;
            }
        }

        /// <summary>
        /// 是否存在记录
        /// </summary>
        /// <returns></returns>
        public bool Exists()
        {
            int originalMaxResults = maxResults;
            int originalFirstResult = firstResult;
            try
            {
                // 只取一行，且不受外层分页约束
                maxResults = 1;
                firstResult = 0;
                return DaoImpl.Exists(this);
            }
            finally
            {
                maxResults = originalMaxResults;
                firstResult = originalFirstResult;
            }
        }

        /// <summary>
        /// 获取记录条数
        /// </summary>
        /// <returns></returns>
        public int GetRecordCount()
        {
            return GetRecordCount(null);
        }

        /// <summary>
        /// 获取记录条数
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public int GetRecordCount(Action<IDao, ICriteria> viewCriteriaCreated)
        {
            return DaoImpl.Count(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 更新指定实体
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Update(string fieldName, object value)
        {
            ArgumentValidation.CheckNull("fieldName", fieldName);
            ArgumentValidation.CheckNull("value", value);
            return Update(new string[] {fieldName}, new object[] {value});
        }

        /// <summary>
        /// 更新指定实体
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public int Update(string[] fieldNames, object[] values)
        {
            if (DaoImpl.EntityConfigurator.Get(EntityName).HasIdField)
            {
                // 有标识的表采用逐条更新方式
                int number = 0;
                IList<Edata> list = DaoImpl.BatchFind(this);
                foreach (Edata data in list)
                {
                    for (int i = 0; i < fieldNames.Length; i++)
                    {
                        data[fieldNames[i]] = values[i];
                    }
                    DaoImpl.Save(data);
                    number++;
                }
                return number;
            }
            else
            {
                // 无标识的表采用批量更新方式
                foreach (object value in values)
                {
                    AddSelect(ValueExpression.Create(value));
                }
                return DaoImpl.Update(fieldNames, this);
            }
        }

        /// <summary>
        /// 删除条件所限定的所有数据
        /// </summary>
        /// <returns></returns>
        public int Delete()
        {
            int number = 0;

            EntityPersister entityPersister = DaoImpl.GetEntityPersister(EntityName);
            if (entityPersister.HasIdentifier)
            {
                // 有标识的用标准删除方式
                foreach (Edata data in DaoImpl.BatchFind(this))
                {
                    data.Status = DataStatus.Deleting;
                    DaoImpl.Save(data);
                    number++;
                }
            }
            else
            {
                // 没有标识的实体的删除用批量删除方式
                number = DaoImpl.BatchDelete(this);
            }

            return number;
        }

        #endregion

        #region 获取查询约定

        /// <summary>
        /// 条件表达式实体
        /// </summary>
        /// <returns></returns>
        internal IEnumerable Expressions
        {
            get { return expressions; }
        }

        /// <summary>
        /// 排序规则
        /// </summary>
        /// <returns></returns>
        internal IEnumerable Orders
        {
            get { return orders; }
        }

        /// <summary>
        /// 关联实体
        /// </summary>
        internal IList<JoinEntry> Joins
        {
            get { return joins; }
        }

        internal void SortJoins()
        {
            if (joinOrdered)
            {
                return;
            }

            joins.Sort(
                delegate(JoinEntry entry1, JoinEntry entry2)
                    {
                        Comparer<string> comparer = Comparer<string>.Default;
                        if (entry1.SourcePrefix != entry2.SourcePrefix)
                        {
                            return comparer.Compare(entry1.SourcePrefix, entry2.SourcePrefix);
                        }
                        else
                        {
                            return comparer.Compare(entry1.JoinPrefix, entry2.JoinPrefix);
                        }
                    });
            joinOrdered = true;
        }

        /// <summary>
        /// 是否排除重复数据
        /// </summary>
        public bool IsDistinct
        {
            get { return forceDistinct || (IsDistinctIfRadiant && HasRadiantJoin); }
        }

        /// <summary>
        /// 当发散时是否排除重复数据
        /// </summary>
        internal bool IsDistinctIfRadiant
        {
            get { return isDistinctIfRadiant; }
        }

        /// <summary>
        /// 特殊指定的选择列表
        /// </summary>
        internal SelectList SelectList
        {
            get { return selectList; }
        }

        /// <summary>
        /// 分组约定
        /// </summary>
        internal ICollection<ExpressionEntry> GroupBys
        {
            get { return groupBys.AsReadOnly(); }
        }

        #endregion

        #region 查询约定包装

        #region Join封装

        /// <summary>
        /// 直接SQL语句的JOIN子句封装
        /// </summary>
        [Serializable]
        internal class SqlJoinEntry
        {
            private string sql;
            private TypedValue[] typedValues;

            /// <summary>
            /// 直接SQL语句的JOIN子句封装
            /// </summary>
            /// <param name="sql"></param>
            /// <param name="typedValues"></param>
            public SqlJoinEntry(string sql, TypedValue[] typedValues)
            {
                this.sql = sql;
                this.typedValues = typedValues;
            }

            public string Sql
            {
                get { return sql; }
            }

            public TypedValue[] TypedValues
            {
                get { return typedValues; }
            }
        }

        [Serializable]
        internal class JoinEntry
        {
            private readonly ICriteria primaryCriteria;
            private readonly IJoinCriteria joinCriteria;
            private readonly string key;
            private readonly JoinType joinType;
            private readonly ExpressionEntry condition;

            private readonly string sourcePrefix;
            private readonly string joinPrefix;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="primaryCriteria"></param>
            /// <param name="joinCriteria"></param>
            /// <param name="key"></param>
            /// <param name="condition"></param>
            /// <param name="joinType"></param>
            /// <param name="sourcePrefix"></param>
            /// <param name="joinPrefix"></param>
            public JoinEntry(ICriteria primaryCriteria, IJoinCriteria joinCriteria, string key, ExpressionEntry condition, JoinType joinType, string sourcePrefix, string joinPrefix)
            {
                this.primaryCriteria = primaryCriteria;
                this.key = key;
                this.joinCriteria = joinCriteria;
                this.condition = condition;

                this.sourcePrefix = sourcePrefix;
                this.joinPrefix = joinPrefix;

                if (string.IsNullOrEmpty(joinPrefix))
                {
                    this.joinType = (joinType == JoinType.None ? JoinType.InnerJoin : joinType);
                }
                else
                {
                    JoinSequence joinSequence = JoinSequence.InternalParseUninitialized(joinPrefix);
                    this.joinType = joinSequence.Last.JoinType;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public string Alias
            {
                get { return joinCriteria.Alias; }
            }

            /// <summary>
            /// 连接类型（关系序列最后一个片段的连接类型或数据源本身的连接类型）
            /// </summary>
            public JoinType JoinType
            {
                get { return joinType; }
            }

            /// <summary>
            /// 主表
            /// </summary>
            public ICriteria PrimaryCriteria
            {
                get { return primaryCriteria; }
            }

            /// <summary>
            /// 连接子表
            /// </summary>
            public IJoinCriteria Criteria
            {
                get { return joinCriteria; }
            }

            /// <summary>
            /// 连接条件
            /// </summary>
            public ExpressionEntry Condition
            {
                get { return condition; }
            }

            /// <summary>
            /// 标识
            /// </summary>
            public string Key
            {
                get { return key; }
            }

            /// <summary>
            /// 
            /// </summary>
            public string SourcePrefix
            {
                get { return sourcePrefix ?? string.Empty; }
            }

            /// <summary>
            /// 
            /// </summary>
            public string JoinPrefix
            {
                get { return joinPrefix ?? string.Empty; }
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns></returns>
        public ICriteria Clone()
        {
            throw new NotImplementedException();
            /*
            CriteriaImpl clone = (CriteriaImpl)Util.Deserialize( Utils.Serialize( this ) );
            if ( daoImpl != null )
            {
                clone.Enable( daoImpl );
            }
            return clone;
             */
        }

        /// <summary>
        /// 共享数据键/值对
        /// </summary>
        public Hashtable Items
        {
            get { return items ??= new Hashtable(); }
        }
    }
}
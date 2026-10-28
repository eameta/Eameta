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
using Ea.Data.Primitive;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 子查询
    /// </summary>
    [Serializable]
    internal sealed class Subcriteria : IJoinCriteria
    {
        private readonly CriteriaImpl parent;
        private readonly string entityName;
        private readonly int entitySn;
        private readonly CriteriaImpl inbuiltCriteria;
        private readonly string _alias;
        private readonly string _key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="entityName"></param>
        /// <param name="alias"></param>
        /// <param name="key"></param>
        public Subcriteria( CriteriaImpl parent, string entityName, string alias, string key )
        {
            this.parent = parent;
            this.entityName = entityName;
            entitySn = parent.Dao.EntityConfigurator.Get(entityName).Sn;
            _alias = alias;
            _key = key;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="inbuiltCriteria"></param>
        /// <param name="alias"></param>
        /// <param name="key"></param>
        public Subcriteria( CriteriaImpl parent, CriteriaImpl inbuiltCriteria, string alias, string key )
        {
            this.parent = parent;
            this.inbuiltCriteria = inbuiltCriteria;
            _alias = alias;
            _key = key;
        }

        /// <summary>
        /// 
        /// </summary>
        public IDao Dao
        {
            get { return parent.Dao; }
        }

        /// <summary>
        /// 是否存在发散关联关系（如：非限制型反向关联关系）
        /// </summary>
        public bool HasRadiantJoin
        {
            get { return parent.HasRadiantJoin; }
        }

        /// <summary>
        /// 禁用查询接口，本操作会断开查询接口的数据库连接
        /// </summary>
        /// <returns></returns>
        public ICriteria Disable()
        {
            if ( inbuiltCriteria != null )
            {
                inbuiltCriteria.Disable();
            }
            return this;
        }

        /// <summary>
        /// 启用查询接口
        /// </summary>
        /// <param name="dao"></param>
        public ICriteria Enable( IDao dao )
        {
            if ( inbuiltCriteria != null )
            {
                inbuiltCriteria.Enable( dao );
            }
            return this;
        }

        /// <summary>
        /// 设置或取消设置查询接口为空查询（即没有任何结果的查询）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria Nothing( bool value )
        {
            return parent.Nothing( value );
        }

        /// <summary>
        /// 是否是空查询
        /// </summary>
        public bool IsNothing
        {
            get { return parent.IsNothing; }
        }

        /// <summary>
        /// 设置锁定选项
        /// </summary>
        /// <param name="lockOptions"></param>
        /// <returns></returns>
        public ICriteria SetLockOptions(LockOptions lockOptions)
        {
            return parent.SetLockOptions(lockOptions);
        }

        /// <summary>
        /// 读取当前锁定选项
        /// </summary>
        public LockOptions LockOptions
        {
            get => parent.LockOptions;
        }

        /// <summary>
        /// 实体名称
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
        public string TemporaryTableName
        {
            get { return parent.TemporaryTableName; }
        }

        /// <summary>
        /// 设置临时表名称
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public ICriteria SetTemporaryTable( string tableName )
        {
            return parent.SetTemporaryTable( tableName );
        }

        /// <summary>
        /// 作为Join的查询
        /// </summary>
        public CriteriaImpl Current
        {
            get { return inbuiltCriteria; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Alias
        {
            get { return _alias; }
        }

        /// <summary>
        /// 生成Join字句的标识
        /// </summary>
        /// <returns></returns>
        public string GenerateSourcePrefix()
        {
            return parent.GenerateSourcePrefix();
        }

        /// <summary>
        /// 生成选择别名
        /// </summary>
        /// <returns></returns>
        public string GenerateSelectAlias()
        {
            return parent.GenerateSelectAlias();
        }

        /// <summary>
        /// 获取选择的别名
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetSelectAlias( int index )
        {
            return parent.GetSelectAlias( index );
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string Key
        {
            get { return _key; }
        }

        /// <summary>
        /// 表达式上下文
        /// </summary>
        public ExpressionContext ExpressionContext
        {
            get { return parent.ExpressionContext; }
        }

        /// <summary>
        /// 批量加入变量
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        public ICriteria AddVariables( NameObjectCollection nameValues )
        {
            return parent.AddVariables( nameValues );
        }

        /// <summary>
        /// 获取具有指定标识的连接子句的实体获取接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public bool TryGetJoinedCriteria( string sourcePrefix, string joinPrefix, out ICriteria criteria )
        {
            if ( String.IsNullOrEmpty( sourcePrefix ) )
            {
                criteria = this;
                return true;
            }

            return parent.TryGetJoinedCriteria( sourcePrefix, joinPrefix, out criteria );
        }

        /// <summary>
        /// 获取数据源前缀对应的数据源查询接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public ICriteria GetSourceCriteria( string sourcePrefix )
        {
            return parent.GetSourceCriteria( sourcePrefix );
        }

        public int FirstResult
        {
            get { return parent.FirstResult; }
        }

        public int MaxResults
        {
            get { return parent.MaxResults; }
        }

        public ICriteria SetMaxResults( int maxResults )
        {
            parent.SetMaxResults( maxResults );
            return this;
        }

        public ICriteria SetFirstResult( int firstResult )
        {
            parent.SetFirstResult( firstResult );
            return this;
        }

        /// <summary>
        /// 设置是否缺省包含长数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria SetDefaultIncludeLong( bool value )
        {
            parent.SetDefaultIncludeLong( value );
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public ICriteria SetTimeout( int timeout )
        {
            parent.SetTimeout( timeout );
            return this;
        }

        /// <summary>
        /// 是否含有指定前缀的Join子句
        /// </summary>
        /// <param name="sourcePrefix">数据源前缀</param>
        /// <param name="joinPrefix">关系前缀</param>
        /// <returns></returns>
        public bool ContainsJoin( string sourcePrefix, string joinPrefix )
        {
            return parent.ContainsJoin( sourcePrefix, joinPrefix );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearCondition()
        {
            return parent.ClearCondition();
        }

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria Add( Expression expression )
        {
            return parent.Add( this, expression );
        }

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <param name="ignoreNull">为空时忽略</param>
        /// <returns></returns>
        public ICriteria Add( Expression expression, bool ignoreNull )
        {
            if ( expression == null )
            {
                return this;
            }
            return parent.Add( this, expression );
        }

        /// <summary>
        /// 内嵌查询接口
        /// </summary>
        public ICriteria InbuiltCriteria
        {
            get { return inbuiltCriteria; }
        }

        /// <summary>
        /// 添加一个选择
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria AddSelect( Expression expression )
        {
            return parent.AddSelect( this, expression, null, null );
        }

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddSelect( Expression expression, string alias )
        {
            return parent.AddSelect( this, expression, alias, null );
        }

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public ICriteria AddSelect( Expression expression, string alias, DataType dataType )
        {
            return parent.AddSelect( this, expression, alias, dataType );
        }

        /// <summary>
        /// 立即加入当前表的全部字段（在排除长数据时，只加入全部短数据字段）
        /// </summary>
        /// <returns></returns>
        /// <remarks>一般不需要调用本接口，除非有特殊的选择需要加入时，先把当前表的全部字段加入的情况</remarks>
        public ICriteria AddSelect()
        {
            return parent.AddSelect();
        }

        /// <summary>
        /// 清空所有选择
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearSelect()
        {
            return parent.ClearSelect();
        }

        /// <summary>
        /// 加入参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void AddParameter( string name, object value )
        {
            parent.AddParameter( name, value );
        }

        /// <summary>
        /// 获取指定参数
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public object GetParameter( string name )
        {
            return parent.GetParameter( name );
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy( Expression expression )
        {
            return parent.AddGroupBy( this, expression, null, null, true );
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy( Expression expression, string alias )
        {
            return parent.AddGroupBy( this, expression, null, alias, true );
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="dataType"></param>
        /// <param name="addSelect"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy( Expression expression, DataType dataType, bool addSelect, string alias )
        {
            return parent.AddGroupBy( expression, dataType, addSelect, alias );
        }

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="addSelect"></param>
        /// <returns></returns>
        public ICriteria AddGroupBy( Expression expression, bool addSelect )
        {
            return parent.AddGroupBy( this, expression, null, null, addSelect );
        }

        /// <summary>
        /// 分组数量
        /// </summary>
        public int GroupByCount
        {
            get { return parent.GroupByCount; }
        }

        /// <summary>
        /// 清空所有分组
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearGroupBy()
        {
            return parent.ClearGroupBy();
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRandomOrder
        {
            get => parent.IsRandomOrder;
            set => parent.IsRandomOrder = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICriteria ClearOrder()
        {
            return parent.ClearOrder();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public ICriteria AddOrder( Order order )
        {
            parent.AddOrder( order );
            return this;
        }

        /// <summary>
        /// 添加排序
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public ICriteria AddOrder(OrderCollection orders)
        {
            parent.AddOrder(orders);
            return this;
        }

        public ICriteria Distinct()
        {
            parent.Distinct();
            return this;
        }

        /// <summary>
        /// 消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria Distinct( bool value )
        {
            parent.Distinct( value );
            return this;
        }

        /// <summary>
        /// 设置当存在数据发生关系时是否消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria DistinctIfRadiant( bool value )
        {
            parent.DistinctIfRadiant( value );
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDistinct
        {
            get => parent.IsDistinct;
        }

        /// <summary>
        /// 是否包含长数据，缺省为不包含
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public ICriteria IncludeLob( bool value )
        {
            parent.IncludeLob( value );
            return this;
        }

        /// <summary>
        /// 是否包含大数据（二进制或文本），注意：当排除重复项时，必然不能包含大数据
        /// </summary>
        public bool IsIncludeLob
        {
            get => parent.IsIncludeLob;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Edata> List()
        {
            return parent.List();
        }

        /// <summary>
        /// 返回多条数据，类型为<see cref="Edata"/>
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public List<Edata> List( Action<IDao, ICriteria> viewCriteriaCreated )
        {
            return parent.List( viewCriteriaCreated );
        }

        /// <summary>
        /// 列出多条数据的标识
        /// </summary>
        /// <returns></returns>
        public List<Comb> GetIds()
        {
            return parent.GetIds();
        }

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        public void ForEach( Predicate<Edata> predicate )
        {
            parent.ForEach( predicate );
        }

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="viewCriteriaCreated"></param>
        public void ForEach(Predicate<Edata> predicate, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            parent.ForEach(predicate, viewCriteriaCreated);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        public List<T> ExecuteScalars<T>(  Expression expression, bool includeNull )
        {
            return parent.ExecuteScalars<T>( expression, includeNull );
        }

        /// <summary>
        /// 获取列表查询语句
        /// </summary>
        /// <returns></returns>
        public string GetSql()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata First()
        {
            return parent.First();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata UniqueResult()
        {
            return parent.UniqueResult();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object ExecuteScalar(Expression expression )
        {
            return parent.ExecuteScalar( expression );
        }

        /// <summary>
        /// 执行一个标量数组查询
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public object[] ExecuteScalar( params Expression[] expressions )
        {
            return parent.ExecuteScalar( expressions );
        }

        /// <summary>
        /// 常用聚合查询
        /// </summary>
        public ICriteriaConverging Converging
        {
            get { return parent.Converging; }
        }

        /// <summary>
        /// 是否存在记录
        /// </summary>
        /// <returns></returns>
        public bool Exists()
        {
            return parent.Exists();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetRecordCount()
        {
            return parent.GetRecordCount();
        }

        /// <summary>
        /// 获取记录条数
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public int GetRecordCount( Action<IDao, ICriteria> viewCriteriaCreated )
        {
            return parent.GetRecordCount( viewCriteriaCreated );
        }

        /// <summary>
        /// 执行聚合计算
        /// </summary>
        /// <returns></returns>
        public SimpleTable GetSimpleTable()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 返回类型为<see cref="SimpleTable"/>的数据
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        public SimpleTable GetSimpleTable( Action<IDao, ICriteria> viewCriteriaCreated )
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int Delete()
        {
            throw new NotImplementedException();
        }

        public int Update( string fieldName, object value )
        {
            return parent.Update( fieldName, value );
        }

        public int Update( string[] fieldNames, object[] values )
        {
            return parent.Update( fieldNames, values );
        }

        public bool ContainsOrder( Expression expression )
        {
            throw new NotImplementedException();
        }

        public int OrdersCount
        {
            get { throw new NotImplementedException(); }
        }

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
            throw new NotImplementedException();
        }

        /// <summary>
        /// 添加连接表查询（添加独立的数据源，并指定连接方式）
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="joinEntityName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        public ICriteria Join(JoinType joinType, string joinEntityName, string sourcePrefix, Expression condition, out ICriteria joinClauseCriteria)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="iCriteria"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        public ICriteria Join(ICriteria iCriteria, string sourcePrefix, string joinPrefix, Expression condition, out ICriteria joinClauseCriteria)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns></returns>
        public ICriteria Clone()
        {
            return parent.Clone();
        }

        /// <summary>
        /// 共享数据键/值对
        /// </summary>
        public Hashtable Items
        {
            get { return parent.Items; }
        }
    }
}

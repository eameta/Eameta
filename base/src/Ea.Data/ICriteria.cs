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
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface ICriteria
    {
        /// <summary>
        /// 
        /// </summary>
        IDao Dao { get; }

        /// <summary>
        /// 是否存在发散关联（如：非限制型反向关联）
        /// </summary>
        bool HasRadiantJoin { get; }

        /// <summary>
        /// 禁用查询接口，本操作会断开查询接口的数据库连接
        /// </summary>
        /// <returns></returns>
        ICriteria Disable();

        /// <summary>
        /// 启用查询接口
        /// </summary>
        /// <param name="dao"></param>
        ICriteria Enable(IDao dao);

        /// <summary>
        /// 设置或取消设置查询接口为空查询（即没有任何结果的查询）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria Nothing(bool value);

        /// <summary>
        /// 是否是空查询
        /// </summary>
        bool IsNothing { get; }

        /// <summary>
        /// 设置锁定选项
        /// </summary>
        /// <param name="lockOptions"></param>
        /// <returns></returns>
        ICriteria SetLockOptions(LockOptions lockOptions);

        /// <summary>
        /// 读取锁定选项
        /// </summary>
        LockOptions LockOptions { get; }

        /// <summary>
        /// 实体名称
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 
        /// </summary>
        int EntitySn { get; }

        /// <summary>
        /// 临时表名称
        /// </summary>
        string TemporaryTableName { get; }

        /// <summary>
        /// 设置临时表名称
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        ICriteria SetTemporaryTable(string tableName);

        /// <summary>
        /// 获取别名
        /// </summary>
        string Alias { get; }

        /// <summary>
        /// 标识
        /// </summary>
        string Key { get; }

        #region 表达式上下相关方法

        /// <summary>
        /// 表达式上下文
        /// </summary>
        ExpressionContext ExpressionContext { get; }

        /// <summary>
        /// 批量加入变量
        /// </summary>
        /// <param name="nameValues"></param>
        /// <returns></returns>
        ICriteria AddVariables(NameObjectCollection nameValues);

        /// <summary>
        /// 加入参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        void AddParameter(string name, object value);

        /// <summary>
        /// 获取指定参数
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        object GetParameter(string name);

        #endregion

        /// <summary>
        /// 第一条记录的顺序数
        /// </summary>
        int FirstResult { get; }

        /// <summary>
        /// 最大记录数
        /// </summary>
        int MaxResults { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria SetMaxResults(int value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria SetFirstResult(int value);

        /// <summary>
        /// 设置是否缺省包含长数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria SetDefaultIncludeLong(bool value);

        /// <summary>
        /// 设置查询的超时时间
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria SetTimeout(int value);

        #region JOIN子句相关方法

        /// <summary>
        /// 生成Join子句的数据源前缀
        /// </summary>
        /// <returns></returns>
        string GenerateSourcePrefix();

        /// <summary>
        /// 获取具有指定标识的连接子句的实体（也可以获取自身）获取接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        bool TryGetJoinedCriteria(string sourcePrefix, string joinPrefix, out ICriteria criteria);

        /// <summary>
        /// 获取数据源前缀对应的数据源查询接口
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        ICriteria GetSourceCriteria(string sourcePrefix);

        /// <summary>
        /// 是否含有指定前缀的Join子句
        /// </summary>
        /// <param name="sourcePrefix">数据源前缀</param>
        /// <param name="joinPrefix">关系前缀</param>
        /// <returns></returns>
        bool ContainsJoin(string sourcePrefix, string joinPrefix);

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="joinEntityName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        ICriteria Join(string joinEntityName, string sourcePrefix, string joinPrefix, Expression condition, out ICriteria joinClauseCriteria);

        /// <summary>
        /// 添加连接表查询（添加独立的数据源，并指定连接方式）
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="joinEntityName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        ICriteria Join(JoinType joinType, string joinEntityName, string sourcePrefix, Expression condition, out ICriteria joinClauseCriteria);

        /// <summary>
        /// 添加连接表查询
        /// </summary>
        /// <param name="inbuilt"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="condition"></param>
        /// <param name="joinClauseCriteria"></param>
        /// <returns></returns>
        ICriteria Join(ICriteria inbuilt, string sourcePrefix, string joinPrefix, Expression condition, out ICriteria joinClauseCriteria);

        #endregion

        #region 条件表达式相关方法

        /// <summary>
        /// 清除全部查询条件
        /// </summary>
        /// <returns></returns>
        ICriteria ClearCondition();

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <returns></returns>
        ICriteria Add(Expression expression);

        /// <summary>
        /// 添加一个表达式
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <param name="ignoreNull">为空时忽略</param>
        /// <returns></returns>
        ICriteria Add(Expression expression, bool ignoreNull);

        #endregion

        #region 选择相关方法

        /// <summary>
        /// 生成选择别名
        /// </summary>
        /// <returns></returns>
        string GenerateSelectAlias();

        /// <summary>
        /// 获取选择的别名
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        string GetSelectAlias(int index);

        /// <summary>
        /// 添加一个选择（使用缺省别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        ICriteria AddSelect(Expression expression);

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        ICriteria AddSelect(Expression expression, string alias);

        /// <summary>
        /// 添加一个选择（使用指定别名）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        ICriteria AddSelect(Expression expression, string alias, DataType dataType);

        /// <summary>
        /// 立即加入当前表的全部字段（在排除长数据时，只加入全部短数据字段）
        /// </summary>
        /// <returns></returns>
        /// <remarks>一般不需要调用本接口，除非有特殊的选择需要加入时，先把当前表的全部字段加入的情况</remarks>
        ICriteria AddSelect();

        /// <summary>
        /// 清空所有选择
        /// </summary>
        /// <returns></returns>
        ICriteria ClearSelect();

        #endregion

        #region 分组相关方法

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        ICriteria AddGroupBy(Expression expression);

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        ICriteria AddGroupBy(Expression expression, string alias);

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="dataType"></param>
        /// <param name="addSelect"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        ICriteria AddGroupBy(Expression expression, DataType dataType, bool addSelect, string alias);

        /// <summary>
        /// 添加分组
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="addSelect"></param>
        /// <returns></returns>
        ICriteria AddGroupBy(Expression expression, bool addSelect);

        /// <summary>
        /// 分组数量
        /// </summary>
        int GroupByCount { get; }

        /// <summary>
        /// 清空所有分组
        /// </summary>
        /// <returns></returns>
        ICriteria ClearGroupBy();

        #endregion

        #region 排序相关方法

        /// <summary>
        /// 随机排序
        /// </summary>
        bool IsRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 清空排序
        /// </summary>
        /// <returns></returns>
        ICriteria ClearOrder();
        
        /// <summary>
        /// 添加排序
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        ICriteria AddOrder(Order order);

        /// <summary>
        /// 添加排序
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        ICriteria AddOrder(OrderCollection orders);

        /// <summary>
        /// 是否包含某个排序
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        bool ContainsOrder(Expression expression);

        /// <summary>
        /// 排序的数量
        /// </summary>
        int OrdersCount { get; }

        #endregion

        #region 消除重复项

        /// <summary>
        /// 消除重复项
        /// </summary>
        /// <returns></returns>
        ICriteria Distinct();

        /// <summary>
        /// 消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria Distinct(bool value);

        /// <summary>
        /// 设置当存在数据发散关系（即一对多关系）时是否消除重复项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria DistinctIfRadiant(bool value);

        /// <summary>
        /// 当前是否为消除重复项
        /// </summary>
        bool IsDistinct { get; }

        #endregion

        #region 是否包含长数据，缺省为不包含

        /// <summary>
        /// 是否包含长数据（Large Object），缺省为不包含
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        ICriteria IncludeLob(bool value);

        /// <summary>
        /// 是否包含大数据（二进制或文本），注意：当排除重复项时，必然不能包含大数据
        /// </summary>
        bool IsIncludeLob { get; }

        #endregion

        /// <summary>
        /// 返回多条数据，类型为<see cref="Edata"/>
        /// </summary>
        /// <returns></returns>
        List<Edata> List();

        /// <summary>
        /// 返回多条数据，类型为<see cref="Edata"/>
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        List<Edata> List(Action<IDao, ICriteria> viewCriteriaCreated);

        /// <summary>
        /// 列出多条数据的标识
        /// </summary>
        /// <returns></returns>
        List<Comb> GetIds();

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        void ForEach(Predicate<Edata> predicate);

        /// <summary>
        /// 逐条查询数据，并逐一调用指定方法，当方法返回假时停止查询
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="viewCriteriaCreated"></param>
        void ForEach(Predicate<Edata> predicate, Action<IDao, ICriteria> viewCriteriaCreated);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        List<T> ExecuteScalars<T>(Expression expression, bool includeNull);

        /// <summary>
        /// 返回类型为<see cref="SimpleTable"/>的数据
        /// </summary>
        /// <returns></returns>
        SimpleTable GetSimpleTable();

        /// <summary>
        /// 返回类型为<see cref="SimpleTable"/>的数据
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        SimpleTable GetSimpleTable(Action<IDao, ICriteria> viewCriteriaCreated);

        /// <summary>
        /// 获取查询语句
        /// </summary>
        /// <returns></returns>
        string GetSql();

        /// <summary>
        /// 返回第一条数据，没有时返回空
        /// </summary>
        /// <returns></returns>
        Edata First();

        /// <summary>
        /// 返回一个唯一值
        /// </summary>
        /// <returns></returns>
        Edata UniqueResult();

        /// <summary>
        /// 执行一个标量查询
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object ExecuteScalar(Expression expression);

        /// <summary>
        /// 执行一个标量数组查询
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        object[] ExecuteScalar(params Expression[] expressions);

        /// <summary>
        /// 常用聚合查询
        /// </summary>
        ICriteriaConverging Converging { get; }

        /// <summary>
        /// 是否存在记录
        /// </summary>
        /// <returns></returns>
        bool Exists();

        /// <summary>
        /// 获取记录条数
        /// </summary>
        /// <returns></returns>
        int GetRecordCount();

        /// <summary>
        /// 获取记录条数
        /// </summary>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        int GetRecordCount(Action<IDao, ICriteria> viewCriteriaCreated);

        /// <summary>
        /// 删除条件所限定的所有数据
        /// </summary>
        /// <returns></returns>
        int Delete();

        /// <summary>
        /// 更新指定实体
        /// </summary>
        /// <param name="fieldName">进行更新的实体项名称</param>
        /// <param name="value">新值</param>
        /// <returns>更新操作所影响的行数</returns>
        int Update(string fieldName, object value);

        /// <summary>
        /// 更新指定实体
        /// </summary>
        /// <param name="fieldNames">进行更新的实体项名称列表</param>
        /// <param name="values">新值列表</param>
        /// <returns>更新操作所影响的行数</returns>
        int Update(string[] fieldNames, object[] values);

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns></returns>
        ICriteria Clone();

        /// <summary>
        /// 共享数据键/值对（用于存放运行时的临时数据，不允许持久化保存）
        /// </summary>
        Hashtable Items { get; }
    }
}
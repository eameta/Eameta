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
using System.Data;
using System.Threading.Tasks;
using Ea.Data.Driver;
using Ea.Data.Schema;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDao : IDisposable
    {
        /// <summary>
        /// 当前运行上下文
        /// </summary>
        IRunningContext RunningContext { get; }

        /// <summary>
        /// 
        /// </summary>
        AbstractDriver Driver { get; }

        /// <summary>
        /// 获取当前数据访问器的数据库连接对象
        /// </summary>
        IDbConnection Connection { get; }

        /// <summary>
        /// 
        /// </summary>
        EntityConfigurator EntityConfigurator { get; }

        /// <summary>
        /// 数据访问器是否已经打开
        /// </summary>
        bool IsOpen { get; }

        /// <summary>
        /// 数据访问器是否已经连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 断开数据库连接
        /// </summary>
        /// <returns></returns>
        IDbConnection Disconnect();

        /// <summary>
        /// 重新连接数据库
        /// </summary>
        void Reconnect();

        /// <summary>
        /// 使用指定的数据库连接对象重新连接到数据源
        /// </summary>
        /// <param name="connection"></param>
        void Reconnect(IDbConnection connection);

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        /// <returns></returns>
        IDbConnection Close();

        /// <summary>
        /// 开始进行事务处理
        /// </summary>
        /// <returns></returns>
        ITransaction BeginTransaction();

        /// <summary>
        /// 开始进行事务处理
        /// </summary>
        /// <param name="isolationLevel">事务隔离级别</param>
        /// <returns></returns>
        ITransaction BeginTransaction(IsolationLevel isolationLevel);

        /// <summary>
        /// 任务管理器
        /// </summary>
        IDaoTaskManager Tasks { get; }

        #region 数据查询操作

        /// <summary>
        /// 粗略获取数据表的记录数
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        int RoughCount(string entityName);

        /// <summary>
        /// 获取数据表的记录数
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        int Count(string entityName);

        /// <summary>
        /// 判断 <see cref="DataKey"/> 所指定的数据是否存在。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        bool Contains(DataKey dataKey);

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        Edata Load(DataKey dataKey, bool refresh)
        {
            return Load(dataKey);
        }

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        Edata Load(DataKey dataKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        Edata Load(string entityName, Comb dataId, bool refresh)
        {
            return Load(entityName, dataId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        Edata Load(string entityName, Comb dataId);

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool TryLoad(DataKey dataKey, bool refresh, out Edata data)
        {
            return TryLoad(dataKey, out data);
        }

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool TryLoad(DataKey dataKey, out Edata data);

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        Task<Edata> LoadAsync(DataKey dataKey, bool refresh)
        {
            return LoadAsync(dataKey);
        }

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        Task<Edata> LoadAsync(DataKey dataKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        Task<Edata> LoadAsync(string entityName, Comb dataId, bool refresh)
        {
            return LoadAsync(entityName, dataId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        Task<Edata> LoadAsync(string entityName, Comb dataId);

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        Task<Edata> TryLoadAsync(DataKey dataKey, bool refresh)
        {
            return TryLoadAsync(dataKey);
        }

        /// <summary>
        /// 使用指定的 <see cref="DataKey"/> 从数据源中载入一个 <see cref="Edata"/>。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        Task<Edata> TryLoadAsync(DataKey dataKey);

        /// <summary>
        /// 获取数据标志
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        string GetToken(DataKey dataKey);

        /// <summary>
        /// 获取数据标志
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        string GetToken(string entityName, Comb dataId);

        /// <summary>
        /// 尝试获取数据标志
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        bool TryGetToken(DataKey dataKey, out string token);

        /// <summary>
        /// 尝试获取数据标志
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        bool TryGetToken(string entityName, Comb dataId, out string token);

        /// <summary>
        /// 获取数据标志
        /// </summary>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        string GetToken(DataIntKey dataIntKey);

        /// <summary>
        /// 获取数据标志
        /// </summary>
        /// <param name="dataIntKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        bool TryGetToken(DataIntKey dataIntKey, out string token);

        #endregion

        #region 数据更新操作

        #region 保存数据（根据数据状态，可能是新增、修改或删除）

        /// <summary>
        /// 保存数据（根据数据状态，可能是新增、修改或删除）
        /// </summary>
        /// <param name="data"></param>
        /// <returns>影响记录数</returns>
        int Save(Edata data);

        /// <summary>
        /// 保存数据（根据数据状态，可能是新增、修改或删除），并对指定字段强制采用版本检查
        /// </summary>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合；为空时等同于 <see cref="Save(Edata)"/></param>
        /// <returns>影响记录数</returns>
        /// <remarks>
        /// 强制版本检查与字段的 <see cref="EntityField.IsUpdatingWithCheckVersion"/> 效果一致：
        /// 修改时 UPDATE 语句为这些字段追加旧值条件（旧值取自 <see cref="Edata.GetOriginal"/>，即使字段本次未 dirty 也检查）；
        /// 删除时 DELETE 语句为这些字段追加当前值（被删除数据的快照值）比较条件。
        /// </remarks>
        int Save(Edata data, IEnumerable<string> checkVersionFieldNames);

        #endregion

        #region 插入数据

        /// <summary>
        /// 批量插入全部查询结果
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="criteria"></param>
        int Insert(string entityName, ICriteria criteria);

        /// <summary>
        /// 批量插入全部查询结果
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        int Insert(string entityName, string[] fieldNames, ICriteria criteria);

        /// <summary>
        /// 批量插入数据（在支持批量插入的数据库中采用高效的插入方式）
        /// </summary>
        /// <param name="table"></param>
        void Insert(EdataTable table);

        #endregion

        #region 更新数据

        /// <summary>
        /// 更新指定数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int Update(Edata data);

        /// <summary>
        /// 按条件更新目标数据（单条数据）
        /// </summary>
        /// <param name="dataKey">数据标识</param>
        /// <param name="fieldNameValues"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        int Update(DataKey dataKey, NameObjectCollection fieldNameValues, Expression condition);

        /// <summary>
        /// 按条件更新目标数据（单条数据）
        /// </summary>
        /// <param name="dataKey">数据标识</param>
        /// <param name="fieldNameValues"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        Task<int> UpdateAsync(DataKey dataKey, NameObjectCollection fieldNameValues, Expression condition);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="entityAlias"></param>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        int Update(string entityAlias, string[] fieldNames, ICriteria criteria);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        int Update(string[] fieldNames, ICriteria criteria);

        /// <summary>
        /// 批量更新，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        /// <param name="returnFieldNames"></param>
        /// <returns></returns>
        SimpleTable Update(string[] fieldNames, ICriteria criteria, string[] returnFieldNames);

        /// <summary>
        /// 异步批量更新，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        /// <param name="returnFieldNames"></param>
        /// <returns></returns>
        Task<SimpleTable> UpdateAsync(string[] fieldNames, ICriteria criteria, string[] returnFieldNames);

        #endregion

        #region 删除数据

        #region 删除单条数据

        /// <summary>
        /// 删除指定数据（数据不存在时忽略，不抛异常）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        int Delete(DataKey dataKey);

        /// <summary>
        /// 删除指定数据（数据不存在时忽略，不抛异常）
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        int Delete(string entityName, Comb dataId);

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        int Delete(DataKey dataKey, bool throwIfNotFound);

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        int Delete(string entityName, Comb dataId, bool throwIfNotFound);

        #endregion

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="entityAlias">待删除表别名</param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        int Delete(string entityAlias, ICriteria criteria);

        /// <summary>
        /// 批量删除（删除当前正在查询的表）
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        int Delete(ICriteria criteria);

        #endregion

        /// <summary>
        /// 清空指定表的所有数据
        /// </summary>
        /// <param name="entityName"></param>
        void ClearUp(string entityName);

        #region 数据删除预报（用于在判断关联时排除即将删除的数据，便于解开双向关联）

        /// <summary>
        /// 预报将要删除的数据（用于在判断关联时进行排除）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        void ForecastDeleting(DataKey dataKey);

        /// <summary>
        /// 取消预报将要删除的数据（用于在判断关联时进行排除）
        /// </summary>
        /// <param name="dataKey"></param>
        void UnforecastDeleting(DataKey dataKey);

        /// <summary>
        /// 是否存在数据的删除预报
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        bool HasForecastDeleting(DataKey dataKey);

        /// <summary>
        /// 获取所有即将删除的数据标识集合
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<Comb> GetAllDeletings(string entityName);

        #endregion

        #endregion

        #region 创建数据查询接口

        /// <summary>
        /// 建立一个标准查询对象接口（缺省不包含二进制大数据）
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICriteria CreateCriteria(string entityName);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="includeLob">缺省是否包含二进制大数据</param>
        /// <returns></returns>
        ICriteria CreateCriteria(string entityName, bool includeLob);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">缺省是否包含大数据大数据（二进制或文本）</param>
        /// <returns></returns>
        ICriteria CreateCriteria(string entityName, string temporaryTableName, bool includeLob);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="includeLob">缺省是否包含大数据（二进制或文本）</param>
        /// <returns></returns>
        ICriteria CreateCriteria(ExpressionResource expressionResource, bool includeLob);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">缺省是否包含二进制大数据</param>
        /// <returns></returns>
        ICriteria CreateCriteria(ExpressionResource expressionResource, string temporaryTableName, bool includeLob);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="includeLob">缺省是否包含大数据（二进制或文本）</param>
        /// <returns></returns>
        ICriteria CreateCriteria(ExpressionContext expressionContext, bool includeLob);

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="temporaryTableName"></param>
        /// <param name="includeLob">缺省是否包含二进制大数据</param>
        /// <returns></returns>
        ICriteria CreateCriteria(ExpressionContext expressionContext, string temporaryTableName, bool includeLob);

        /// <summary>
        /// 获取层次型数据查询接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ITreeQuery CreateTree(string entityName);

        #endregion

        #region 临时表相关方法

        /// <summary>
        /// 注册临时表（系统会确保临时表已生成）
        /// </summary>
        /// <param name="table"></param>
        bool RegisterTemporary(SchemaTable table);

        #endregion

        /// <summary>
        /// 获取表信息
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        TableInfo GetTableInfo(string entityName);

        /// <summary>
        /// 直接执行SQL语句
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>受影响的行数</returns>
        int ExecuteSql(string sql);

        /// <summary>
        /// 判断数据源中是否存在指定的表
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        bool TableIsExists(string tableName);

        /// <summary>
        /// 判断数据源中的指定表中是否存在指定的字段。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        bool ColumnIsExists(string tableName, string columnName);
    }
}
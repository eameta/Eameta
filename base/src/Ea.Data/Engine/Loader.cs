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
using System.Data.Common;
using System.Reflection;
using System.Threading.Tasks;
using Ea.Data.Driver;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 数据载入操作工具基类
    /// </summary>
    internal abstract class Loader
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 查询结果缓存的最大行数：超过该行数的查询结果不写缓存，避免大结果集挤占内存。
        /// </summary>
        protected const int CriteriaCacheMaxRows = 21;

        private SqlString sqlString;

        /// <summary>
        /// 载入器的持久化工具
        /// </summary>
        protected abstract EntityPersister Persister { get; }

        #region 通用列表查询

        /// <summary>
        /// 获取列表的SQL语句
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        protected string GetSqlOfList(DaoImpl daoImpl, QueryParameters queryParameters)
        {
            if (SqlString == null || SqlString.IsEmpty)
            {
                throw new QueryException("SqlString is null or empty.");
            }

            IDbCommand commandcmd = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            return commandcmd.CommandText;
        }

        /// <summary>
        /// 载入数据实体
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="cacheHelper"></param>
        /// <param name="queryParameters">查询参数</param>
        /// <param name="distribution"></param>
        /// <returns></returns>
        protected List<Edata> InnerList(DaoImpl daoImpl, ILoaderCacheHelper cacheHelper, QueryParameters queryParameters, ResultDistribution distribution)
        {
            if (SqlString == null || SqlString.IsEmpty)
            {
                throw new QueryException("SqlString is null or empty.");
            }

            // 尝试从缓存中读取
            // 这里排除了有关联项的查询，因为关联项不在缓存中
            if (cacheHelper != null && !distribution.HasJoin)
            {
                List<Edata> cacheData = cacheHelper.GetEdatas();
                if (cacheData != null)
                {
                    return cacheData;
                }
            }

            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            if (queryParameters.Callable)
            {
                command.CommandType = CommandType.StoredProcedure;
            }

            List<Edata> results = new List<Edata>();
            IDataReader reader = GetResult(command, selection, daoImpl);
            Logger.Start(nameof(InnerList), "SqlExecute", "SqlExecute Reader " + Persister.Entity.Name);
            try
            {
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    Edata result = distribution.Hydrate(daoImpl, reader, Persister.Entity.Name);
                    results.Add(result);
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to read {Persister.Entity.Name}'s reader.", ex);
                throw new QueryException($"Fail to read {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                Logger.Stop();
                daoImpl.Batcher.CloseQueryCommand(command, reader);
            }

            if (cacheHelper != null && !distribution.HasJoin && results.Count <= CriteriaCacheMaxRows)
            {
                cacheHelper.SetEdatas(results);
            }
            return results;
        }

        /// <summary>
        /// 载入数据实体
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="cacheHelper"></param>
        /// <param name="queryParameters">查询参数</param>
        /// <param name="distribution"></param>
        /// <returns></returns>
        protected async Task<List<Edata>> InnerListAsync(DaoImpl daoImpl, ILoaderCacheHelper cacheHelper, QueryParameters queryParameters, ResultDistribution distribution)
        {
            if (SqlString == null || SqlString.IsEmpty)
            {
                throw new QueryException("SqlString is null or empty.");
            }

            // 尝试从缓存中读取
            // 这里排除了有关联项的查询，因为关联项不在缓存中
            if (cacheHelper != null && !distribution.HasJoin)
            {
                List<Edata> cacheData = cacheHelper.GetEdatas();
                if (cacheData != null)
                {
                    return cacheData;
                }
            }

            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            if (queryParameters.Callable)
            {
                command.CommandType = CommandType.StoredProcedure;
            }

            List<Edata> results = new List<Edata>();
            DbDataReader reader = await GetResultAsync(command, selection, daoImpl);
            Logger.Start(nameof(InnerList), "SqlExecute", "SqlExecute Reader " + Persister.Entity.Name);
            try
            {
                int count;
                for (count = 0; count < maxRows && await reader.ReadAsync(); count++)
                {
                    Edata result = distribution.Hydrate(daoImpl, reader, Persister.Entity.Name);
                    results.Add(result);
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to read {Persister.Entity.Name}'s reader.", ex);
                throw new QueryException($"Fail to read {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                Logger.Stop();
                daoImpl.Batcher.CloseQueryCommand(command, reader);
            }

            if (cacheHelper != null && !distribution.HasJoin && results.Count <= CriteriaCacheMaxRows)
            {
                cacheHelper.SetEdatas(results);
            }
            return results;
        }

        /// <summary>
        /// 载入数据实体
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="queryParameters">查询参数</param>
        /// <param name="distribution"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        protected void InnerForEach(DaoImpl daoImpl, QueryParameters queryParameters, ResultDistribution distribution, Predicate<Edata> predicate)
        {
            if (SqlString == null || SqlString.IsEmpty)
            {
                throw new QueryException("尚未准备SQL语句。");
            }

            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            if (queryParameters.Callable)
            {
                command.CommandType = CommandType.StoredProcedure;
            }

            IDataReader reader = GetResult(command, selection, daoImpl);
            Logger.Start(nameof(InnerForEach), "SqlExecute", "SqlExecute Reader " + Persister.Entity.Name);
            try
            {
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    Edata result = distribution.Hydrate(daoImpl, reader, Persister.Entity.Name);
                    if (!predicate(result))
                    {
                        return;
                    }
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to read {Persister.Entity.Name}'s reader.", ex);
                throw new QueryException($"Fail to read {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                Logger.Stop();
                daoImpl.Batcher.CloseQueryCommand(command, reader);
            }
        }

        #endregion

        #region 聚合查询

        /// <summary>
        /// 执行聚合查询
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        protected DataTable DoConverge(DaoImpl dao, QueryParameters queryParameters)
        {
            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;

            int fieldCount = Persister.Fields.Length;
            EntityField[] fields = Persister.Fields;

            DataTable table = new DataTable(Persister.Entity.Name);
            for (int i = 0; i < fields.Length; i++)
            {
                EntityField field = fields[i];
                table.Columns.Add(field.Name, field.DataType.NetType);
            }

            string[] columnNames = Persister.ColumnNames;
            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, dao);
            IDataReader reader = GetResult(command, null, dao);
            try
            {
                DataTypeSqlAdapterManager dataTypeSqlAdapterManager = dao.Driver.DataTypes;
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    DataRow row = table.NewRow();

                    if (reader.FieldCount != fieldCount)
                    {
                        // 出错
                    }

                    for (int index = 0; index < fieldCount; index++)
                    {
                        EntityField field = fields[index];
                        row[field.Name] = dataTypeSqlAdapterManager.NullSafeGet(field.DataType, reader, columnNames[index]);
                    }

                    table.Rows.Add(row);
                }

                return table;
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception sqle)
            {
                throw new QueryException(sqle.Message, sqle);
            }
            finally
            {
                dao.Batcher.CloseCommand(command, reader);
            }
        }

        #endregion

        #region 简单类型数据列表查询

        /// <summary>
        /// 执行简单类型数据列表查询
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="queryParameters"></param>
        /// <param name="distribution"></param>
        /// <returns>带类型限制的数据表</returns>
        protected SimpleTable DoSelect(DaoImpl dao, QueryParameters queryParameters, ResultDistribution distribution)
        {
            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;

            SimpleTable table = new SimpleTable(distribution.CreateTypedTableDefine());

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, dao);
            IDataReader reader = GetResult(command, selection, dao);
            try
            {
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    distribution.Fill(dao, table, reader);
                }

                return table;
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to read {Persister.Entity.Name}'s reader.", ex);
                throw new QueryException($"Fail to read {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                dao.Batcher.CloseCommand(command, reader);
            }
        }

        #endregion

        #region 多标量查询

        /// <summary>
        /// 执行多标量查询（纵向的单标量多行数据）
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="cacheHelper"></param>
        /// <param name="queryParameters"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        protected List<T> DoScalars<T>(DaoImpl daoImpl, ILoaderCacheHelper cacheHelper, QueryParameters queryParameters, bool includeNull)
        {
            // 尝试从缓存中读取
            if (cacheHelper != null)
            {
                object[] cacheData = cacheHelper.GetScalars();
                if (cacheData != null)
                {
                    return CUtil.Convert(cacheData, obj => (T)obj);
                }
            }

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);

            List<T> results = new List<T>();
            RowSelection selection = queryParameters.RowSelection;
            int maxRows = HasMaxRows(selection) ? selection.Size : int.MaxValue;
            IDataReader reader = GetResult(command, selection, daoImpl);
            try
            {
                int count;
                for (count = 0; count < maxRows && reader.Read(); count++)
                {
                    object value = reader[0];
                    if (includeNull && value is DBNull)
                    {
                        value = default(T);
                    }
                    else if (value is Guid guid)
                    {
                        value = daoImpl.Driver.FromDbValue(guid);
                    }
                    results.Add((T)value);
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to read {Persister.Entity.Name}'s reader.", ex);
                throw new QueryException($"Fail to read {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command, reader);
            }

            if (cacheHelper != null)
            {
                cacheHelper.SetScalars(results.ToArray());
            }
            return results;
        }

        #endregion

        #region 标量查询

        /// <summary>
        /// 执行一个标量查询
        /// </summary>
        /// <param name="daoImpl">数据查询对象</param>
        /// <param name="cacheHelper"></param>
        /// <param name="queryParameters">查询参数</param>
        /// <returns></returns>
        protected object DoExecuteScalar(DaoImpl daoImpl, ILoaderCacheHelper cacheHelper, QueryParameters queryParameters)
        {
            // 尝试从缓存中读取
            if (cacheHelper != null)
            {
                object cacheData = cacheHelper.GetScalar();
                if (cacheData != null)
                {
                    return cacheData;
                }
            }

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            object result;
            try
            {
                result = daoImpl.Batcher.ExecuteScalar(command);
                if (result is Guid guid)
                {
                    result = daoImpl.Driver.FromDbValue(guid);
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute {Persister.Entity.Name}'s scalar by sql: {command.CommandText}", ex);
                throw new QueryException($"Fail to execute {Persister.Entity.Name}'s scalar.", ex);
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
            }

            if (cacheHelper != null && result is not DBNull)
            {
                cacheHelper.SetScalar(result);
            }
            return result;
        }

        /// <summary>
        /// 执行一个标量数组查询（横向的多个标量）
        /// </summary>
        /// <param name="daoImpl">数据查询对象</param>
        /// <param name="cacheHelper"></param>
        /// <param name="queryParameters">查询参数</param>
        /// <returns></returns>
        protected object[] DoExecuteScalarArray(DaoImpl daoImpl, ILoaderCacheHelper cacheHelper, QueryParameters queryParameters)
        {
            // 尝试从缓存中读取
            if (cacheHelper != null)
            {
                object[] cacheData = cacheHelper.GetScalars();
                if (cacheData != null)
                {
                    return cacheData.Length == 0 ? null : cacheData;
                }
            }

            IDbCommand command = PrepareQueryCommand(SqlString, queryParameters, daoImpl);
            string commandText = command.CommandText;
            object[] results;
            IDataReader reader = null;
            try
            {
                reader = daoImpl.Batcher.ExecuteReader(command);
                if (reader.Read())
                {
                    results = new object[reader.FieldCount];
                    reader.GetValues(results);
                }
                else
                {
                    results = new object[0];
                }
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute {Persister.Entity.Name}'s reader by sql: {commandText}", ex);
                throw new QueryException($"Fail to execute {Persister.Entity.Name}'s reader.", ex);
            }
            finally
            {
                // 必须带上 reader：SQL Server 下未关闭的 DataReader 会占住连接，
                // 导致后续查询报“There is already an open DataReader associated with this Command”。
                daoImpl.Batcher.CloseCommand(command, reader);
            }

            if (cacheHelper != null)
            {
                // 多值必须走 SetScalars：SetScalar 走单值 visitor，无法序列化 object[]。
                cacheHelper.SetScalars(results);
            }
            return results.Length == 0 ? null : results;
        }

        #endregion

        #region 查询数据库

        /// <summary>
        /// 查询数据库时所使用的语法对象，<see cref="SqlString"/>。
        /// </summary>
        protected internal SqlString SqlString
        {
            get { return sqlString; }
            set { sqlString = value; }
        }

        /// <summary>
        /// 预备查询用命令
        /// </summary>
        /// <param name="_sqlString">查询语句</param>
        /// <param name="parameters">参数对象</param>
        /// <param name="dao"></param>
        /// <returns></returns>
        /// <remarks>
        /// 在本方法中将准备好 <see cref="IDbCommand"/> 对象。
        /// 并且根据是否进行分页而生相应的 <c>LIMIT</c> 语法。
        /// </remarks>
        protected virtual IDbCommand PrepareQueryCommand(SqlString _sqlString, QueryParameters parameters, DaoImpl dao)
        {
            AbstractDriver driver = dao.Factory.Driver;

            RowSelection selection = parameters.RowSelection;
            // 使用Limit语句
            bool useLimit = UseLimit(driver, dao, selection);
            // 是否指定了首条数据的索引数
            bool hasFirstRow = GetFirstRowIndex(selection) > 0;
            // 是否使用查询偏移（首先要驱动支持Limit语句以及偏移，其次要指定了首条数据的位置）
            bool useOffset = hasFirstRow && useLimit && driver.GetIsSupportLimitOffset(dao);

            if (useLimit)
            {
                _sqlString = driver.GetLimitSqlString(_sqlString.Trim(), useOffset ? GetFirstRowIndex(selection) : 0, GetMaxOrLimit(driver, selection));
            }

            IDbCommand command = dao.Batcher.PrepareCommand(_sqlString);

            if (selection != null && selection.Timeout != RowSelection.NoValue)
            {
                command.CommandTimeout = selection.Timeout;
            }

            int colIndex = 0;

            colIndex += BindPositionalParameters(dao, command, parameters, colIndex);
            colIndex += BindNamedParameters(dao, command, parameters.NamedParameters, colIndex);

            if (useLimit)
            {
                BindLimitParameters(command, colIndex, selection, dao);
            }

            return command;
        }

        /// <summary>
        /// 加入所有参数到命令中
        /// </summary>
        /// <param name="command"></param>
        /// <param name="parameters"></param>
        /// <param name="dao"></param>
        protected void AddParameters(IDbCommand command, QueryParameters parameters, DaoImpl dao)
        {
            AbstractDriver database = dao.Factory.Driver;

            RowSelection selection = parameters.RowSelection;
            bool useLimit = UseLimit(database, dao, selection);

            int colIndex = 0;

            colIndex += BindPositionalParameters(dao, command, parameters, colIndex);
            colIndex += BindNamedParameters(dao, command, parameters.NamedParameters, colIndex);

            if (useLimit)
            {
                BindLimitParameters(command, colIndex, selection, dao);
            }
        }

        /// <summary>
        /// 绑定命名参数
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="command">命令对象</param>
        /// <param name="namedParams">参数字典</param>
        /// <param name="start">开始位置</param>
        /// <returns></returns>
        protected virtual int BindNamedParameters(IDao dao, IDbCommand command, IDictionary namedParams, int start)
        {
            if (namedParams != null)
            {
                int result = 0;

                DataTypeSqlAdapterManager dataTypeSqlAdapterManager = dao.Driver.DataTypes;
                foreach (DictionaryEntry de in namedParams)
                {
                    string name = (string) de.Key;
                    TypedValue typedValue = (TypedValue) de.Value;
                    DataType type = typedValue.Type;
                    int[] locs = GetNamedParameterLocs(name);
                    for (int i = 0; i < locs.Length; i++)
                    {
                        dataTypeSqlAdapterManager.NullSafeSetParameter(type, command, locs[i] + start, typedValue.Value);
                    }

                    result += locs.Length;
                }

                return result;
            }

            return 0;
        }

        /// <summary>
        /// 获取命名参数位置
        /// </summary>
        /// <param name="name">参数名称</param>
        /// <returns></returns>
        protected virtual int[] GetNamedParameterLocs(string name)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 绑定分页用参数
        /// </summary>
        /// <param name="command">命令对象，<see cref="IDbCommand"/>。</param>
        /// <param name="index">参数开始位置</param>
        /// <param name="selection">分页选择行为</param>
        /// <param name="dao">数据访问对象</param>
        /// <returns></returns>
        private static int BindLimitParameters(IDbCommand command, int index, RowSelection selection, DaoImpl dao)
        {
            AbstractDriver driver = dao.Factory.Driver;

            // 不支持Limit的参数绑定（直接返回）
            if (!driver.GetIsSupportParameterLimit(dao))
            {
                return 0;
            }

            if (!HasMaxRows(selection))
            {
                throw new QueryException("未设置记录获取最大条数！");
            }

            int first = GetFirstRowIndex(selection);
            int lastOrMax = GetMaxOrLimit(driver, selection);

            bool hasFirstRow = (first > 0 && driver.GetIsSupportLimitOffset(dao)) || !driver.IsSupportLimitOffsetIgnore;
            bool reverse = driver.BindLimitParametersInReverseOrder;

            if (hasFirstRow)
            {
                ((IDataParameter) command.Parameters[index + (reverse ? 1 : 0)]).Value = first;
            }

            ((IDataParameter) command.Parameters[index + ((reverse || !hasFirstRow) ? 0 : 1)]).Value = lastOrMax;

            return hasFirstRow ? 2 : 1;
        }

        /// <summary>
        /// 绑定位置参数
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="command">命令对象，<see cref="IDbCommand"/>。</param>
        /// <param name="parameters">参数</param>
        /// <param name="start">开始位置</param>
        /// <returns></returns>
        private static int BindPositionalParameters(IDao dao, IDbCommand command, QueryParameters parameters, int start)
        {
            AbstractDriver driver = dao.Driver;
            object[] values = parameters.PostitionalParameterValues;
            DataType[] types = parameters.PositionalParameterTypes;

            DataTypeSqlAdapterManager dataTypeSqlAdapterManager = dao.Driver.DataTypes;
            int span = 0;
            for (int i = 0; i < values.Length; i++)
            {
                dataTypeSqlAdapterManager.NullSafeSetParameter(types[i], command, start + span, values[i]);
                span++;
            }

            return span;
        }

        /// <summary>
        /// 获取查询的最大行数
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="selection"></param>
        /// <returns></returns>
        private static int GetMaxOrLimit(AbstractDriver driver, RowSelection selection)
        {
            int firstRow = GetFirstRowIndex(selection);
            int lastRow = selection.Size;

            return driver.IsLimitByMax ? lastRow + firstRow : lastRow;
        }

        /// <summary>
        /// 获取起始数据索引数，没有选区时默认为零
        /// </summary>
        /// <param name="selection"></param>
        /// <returns></returns>
        private static int GetFirstRowIndex(RowSelection selection)
        {
            return (selection == null) ? 0 : selection.First;
        }

        /// <summary>
        /// 是否使用Limit语句
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dao"></param>
        /// <param name="selection"></param>
        /// <returns></returns>
        private static bool UseLimit(AbstractDriver driver, IDao dao, RowSelection selection)
        {
            return driver.GetIsSupportLimit(dao) && HasMaxRows(selection);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="selection"></param>
        /// <returns></returns>
        private static bool HasMaxRows(RowSelection selection)
        {
            return selection != null
                     && selection.Size != RowSelection.NoValue
                     && selection.Size != Int32.MaxValue;
        }

        /// <summary>
        /// 在记录集中前进
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="selection"></param>
        private static void Advance(IDataReader reader, RowSelection selection)
        {
            int firstRow = GetFirstRowIndex(selection);
            if (firstRow != 0)
            {
                Logger.Start(firstRow.ToString(), "SqlExecute", "SqlExecute Reader", "SqlExecute Reader Advance");
                try
                {
                    for (int i = 0; i < firstRow; i++)
                    {
                        reader.Read();
                    }
                }
                finally
                {
                    Logger.Stop();
                }
            }
        }

        #endregion

        #region 组装查询结果

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="selection"></param>
        /// <param name="dao"></param>
        /// <returns></returns>
        private static IDataReader GetResult(IDbCommand command, RowSelection selection, DaoImpl dao)
        {
            IDataReader reader = null;
            string commandText = command.CommandText;
            try
            {
                reader = dao.Batcher.ExecuteReader(command);

                AbstractDriver driver = dao.Factory.Driver;
                if (!driver.GetIsSupportLimitOffset(dao) || !UseLimit(driver, dao, selection))
                {
                    Advance(reader, selection);
                }

                return reader;
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch(EaException ex)
            {
                if (ex.HighestLevel == ExceptionLevel.Fatal)
                {
                    throw;
                }

                dao.Batcher.CloseQueryCommand(command, reader);
                Logger.Error($"Fail to execute reader with sql: {commandText}", ex);
                throw new QueryException("Fail to execute reader", ex);
            }
            catch (Exception ex)
            {
                dao.Batcher.CloseQueryCommand(command, reader);
                Logger.Error($"Fail to execute reader with sql: {commandText}", ex);
                throw new QueryException("Fail to execute reader", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="selection"></param>
        /// <param name="dao"></param>
        /// <returns></returns>
        private static async Task<DbDataReader> GetResultAsync(IDbCommand command, RowSelection selection, DaoImpl dao)
        {
            DbDataReader reader = null;
            string commandText = command.CommandText;
            try
            {
                reader = await dao.Batcher.ExecuteReaderAsync(command);

                AbstractDriver driver = dao.Factory.Driver;
                if (!driver.GetIsSupportLimitOffset(dao) || !UseLimit(driver, dao, selection))
                {
                    Advance(reader, selection);
                }

                return reader;
            }
            catch (ConnectionException)
            {
                throw;
            }
            catch (EaException ex)
            {
                if (ex.HighestLevel == ExceptionLevel.Fatal)
                {
                    throw;
                }

                dao.Batcher.CloseQueryCommand(command, reader);
                Logger.Error($"Fail to execute reader with sql: {commandText}", ex);
                throw new QueryException("Fail to execute reader", ex);
            }
            catch (Exception ex)
            {
                dao.Batcher.CloseQueryCommand(command, reader);
                Logger.Error($"Fail to execute reader with sql: {commandText}", ex);
                throw new QueryException("Fail to execute reader", ex);
            }
        }

        #endregion

        /// <summary>
        /// 创建 Where 子句
        /// </summary>
        /// <param name="tableAlias">表别名</param>
        /// <param name="columnName">列名称</param>
        /// <param name="uniqueKeyType">列数据类型</param>
        /// <returns></returns>
        protected static SqlStringBuilder BuildSqlStringOfWhere(string tableAlias, string columnName, DataType uniqueKeyType)
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, tableAlias, uniqueKeyType);

            string prefix = tableAlias + SqlString.DOT;

            SqlStringBuilder whereString = new SqlStringBuilder();
            whereString.Add(prefix)
                .Add(new DbObjectName(columnName))
                .Add(" = ")
                .Add(sqlParameter);

            return whereString;
        }
    }
}
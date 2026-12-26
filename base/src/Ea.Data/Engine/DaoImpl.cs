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
using System.Reflection;
using System.Threading.Tasks;
using Ea.Caching;
using Ea.Data.Caching;
using Ea.Data.Driver;
using Ea.Data.Properties;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using Ea.Expressive;
using Ea.Logging;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DaoImpl : IDao
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        #region 私有成员

        private readonly DaoFactoryImpl factory;
        private IRunningContext runningContext;
        private IDbConnection connection;
        private readonly IInterceptor interceptor;
        private readonly DaoOptions options;

        private AdoTransaction transaction;
        private readonly Batcher batcher;

        private bool connected;
        private bool needCloseConnection;
        private bool closed;
        private bool isCurrentTransaction;
        private DaoTaskManager tasks;

        // 标识资源是否被释放过
        private bool isDisposed;

        // 记住所有创建的ICriteria，以便于在DaoImpl被销毁时将这些ICriteria中保存的IDao实例一一清除。
        private List<ICriteria> criteriaList = new List<ICriteria>();

        // 即将删除的数据预报登记
        private readonly Dictionary<int, Dictionary<Comb, DataKey>> forecastDeletings = new Dictionary<int, Dictionary<Comb, DataKey>>();

        // 临时表登记
        private readonly Dictionary<string, SchemaTable> temporaryTables = new Dictionary<string, SchemaTable>();

        #endregion

        #region 构造函数

        /// <summary>
        ///  
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="factory">数据库访问器工厂</param>
        /// <param name="connection">数据库连接对象</param>
        /// <param name="interceptor"></param>
        /// <param name="options"></param>
        internal DaoImpl(IRunningContext runningContext, DaoFactoryImpl factory, IDbConnection connection, IInterceptor interceptor, DaoOptions options)
        {
            Debug.Assert(factory != null);

            this.runningContext = runningContext;
            this.factory = factory;
            this.connection = connection;
            this.interceptor = interceptor;
            this.options = options ?? DaoOptions.Default;
            tasks = new DaoTaskManager(this);

            connected = (connection != null);
            // 未传入数据库连接时，需要DaoImpl自己打开数据库连接，这时候就需要自己关闭连接
            needCloseConnection = !connected;

            batcher = new Batcher(this);

            Cache = new DataCache(runningContext, Factory.EntityConfigurator.EnableCache ? runningContext.Kernel.DataCache : NullTaggedCache.Instance);
        }

        #endregion

        /// <summary>
        /// 获取数据操作器工厂
        /// </summary>
        public IDaoFactory Factory
        {
            get { return factory; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IRunningContext RunningContext
        {
            get { return runningContext; }
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractDriver Driver
        {
            get { return factory.Driver; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityConfigurator EntityConfigurator
        {
            get { return Factory.EntityConfigurator; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataCache Cache
        {
            get;
            private set;
        }

        #region 数据源架构查询

        /// <summary>
        /// 数据源中是否存在指定的表
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public bool TableIsExists(string tableName)
        {
            string sql = factory.Driver.GetExistsTableString(tableName);
            return ExecuteCount(sql) == 1;
        }

        /// <summary>
        /// 指定表中是否存在指定的字段
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public bool ColumnIsExists(string tableName, string columnName)
        {
            string sql = factory.Driver.GetExistsColumnString(tableName, columnName);
            return ExecuteCount(sql) == 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        private int ExecuteCount(string sql)
        {
            try
            {
                IDbCommand command = Batcher.PrepareCommand(sql);

                try
                {
                    int result = Convert.ToInt32(batcher.ExecuteScalar(command));
                    return result;
                }
                finally
                {
                    batcher.CloseCommand(command);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute scalar with sql: {sql}", ex);
                throw new QueryException("Fail to execute scalar.", ex);
            }
        }

        /// <summary>
        /// 执行返回标量的 SQL 语句（仅供内部基础设施如数据库锁使用）
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        internal object ExecuteScalarSql(string sql)
        {
            ArgumentValidation.CheckNull(nameof(sql), sql);
            IDbCommand command = Batcher.PrepareCommand(sql);
            try
            {
                command.CommandType = CommandType.Text;
                return batcher.ExecuteScalar(command);
            }
            finally
            {
                batcher.CloseCommand(command);
            }
        }

        #endregion

        #region 数据操作

        /// <summary>
        /// 粗略获取数据表的记录数
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public int RoughCount(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return factory.Driver.IsSupportCursoryTableCount ? Factory.Driver.CursoryTableCount(this, entityName) : CreateCriteria(entityName).GetRecordCount();
        }

        /// <summary>
        /// 获取数据表的记录数。
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public int Count(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return CreateCriteria(entityName).GetRecordCount();
        }

        /// <summary>
        /// 判断 <see cref="DataKey"/> 所指定的数据是否存在。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool Contains(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            EntityPersister persister = GetEntityPersister(dataKey);
            return persister.Contains(this, dataKey.Id);
        }

        #region 载入指定主键值的数据，找不到时抛出异常

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public Edata Load(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return LoadImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, true);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        public Edata Load(DataKey dataKey, bool refresh)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return LoadImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, true, refresh);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public Edata Load(string entityName, Comb dataId)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            return LoadImpl(entityName, EntityConfigurator.Get(entityName).Sn, dataId, true);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        public Edata Load(string entityName, Comb dataId, bool refresh)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            return LoadImpl(entityName, EntityConfigurator.Get(entityName).Sn, dataId, true, refresh);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public async Task<Edata> LoadAsync(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return await LoadImplAsync(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, true);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        public async Task<Edata> LoadAsync(DataKey dataKey, bool refresh)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return await LoadImplAsync(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, true, refresh);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public async Task<Edata> LoadAsync(string entityName, Comb dataId)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            return await LoadImplAsync(entityName, EntityConfigurator.Get(entityName).Sn, dataId, true);
        }

        /// <summary>
        /// 载入指定主键值的数据，找不到时抛出异常。
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        public async Task<Edata> LoadAsync(string entityName, Comb dataId, bool refresh)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            return await LoadImplAsync(entityName, EntityConfigurator.Get(entityName).Sn, dataId, true, refresh);
        }

        #endregion

        #region 尝试载入指定主键值的数据

        /// <summary>
        /// 尝试载入指定主键值的数据。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryLoad(DataKey dataKey, out Edata data)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            data = LoadImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, false);
            return data != null;
        }

        /// <summary>
        /// 尝试载入指定主键值的数据。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryLoad(DataKey dataKey, bool refresh, out Edata data)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            data = LoadImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, false, refresh);
            return data != null;
        }

        /// <summary>
        /// 尝试载入指定主键值的数据。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public async Task<Edata> TryLoadAsync(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return await LoadImplAsync(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, false);
        }

        /// <summary>
        /// 尝试载入指定主键值的数据。
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="refresh">是否强制刷新（先清除该行及相关查询缓存，再从数据库读取）</param>
        /// <returns></returns>
        public async Task<Edata> TryLoadAsync(DataKey dataKey, bool refresh)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return await LoadImplAsync(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, false, refresh);
        }

        #endregion

        #region 获取数据标志

        #region 获取普通数据标志

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public string GetToken(string entityName, Comb dataId)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            return GetTokenImpl(entityName, EntityConfigurator.Get(entityName).Sn, dataId, true);
        }

        /// <summary>
        /// 获取数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public string GetToken(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return GetTokenImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, true);
        }

        /// <summary>
        /// 获取数据标识
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TryGetToken(string entityName, Comb dataId, out string token)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(dataId), dataId);
            token = GetTokenImpl(entityName, EntityConfigurator.Get(entityName).Sn, dataId, false);
            return token != null;
        }

        /// <summary>
        /// 获取数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TryGetToken(DataKey dataKey, out string token)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            token = GetTokenImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, false);
            return token != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <param name="dataId"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        private string GetTokenImpl(string entityName, int entitySn, Comb dataId, bool throwIfNotFound)
        {
            Kernel kernel = runningContext.Kernel;
            TokenCacheVisitor cache = Cache.Token;

            string token;
            if (cache.TryGet(new DataKey(entitySn, dataId), out token, out long epoch))
            {
                return token;
            }

            Edata data = LoadImpl(entityName, entitySn, dataId, throwIfNotFound);
            if (data == null)
            {
                return null;
            }

            token = data.GetToken(kernel);
            cache.Set(Transaction, data.DataKey, token, epoch);
            return token;
        }

        #endregion

        #region 获取字典数据标识

        /// <summary>
        /// 获取字典数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public string GetToken(DataIntKey dataIntKey)
        {
            return GetTokenImpl(EntityConfigurator.Get(dataIntKey.EntitySn).Name, dataIntKey.EntitySn, dataIntKey.Id, true);
        }

        /// <summary>
        /// 获取字典数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TryGetToken(DataIntKey dataIntKey, out string token)
        {
            token = GetTokenImpl(EntityConfigurator.Get(dataIntKey.EntitySn).Name, dataIntKey.EntitySn, dataIntKey.Id, false);
            return token != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <param name="dataIntId"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        private string GetTokenImpl(string entityName, int entitySn, int dataIntId, bool throwIfNotFound)
        {
            Kernel kernel = runningContext.Kernel;

            Token2CacheVisitor cache = Cache.Token2;

            string token;
            if (cache.TryGet(new DataIntKey(entitySn, dataIntId), out token, out long epoch))
            {
                return token;
            }

            EntityPersister persister = GetEntityPersister(entityName);
            Edata data = CreateCriteria(entityName)
                .Add(persister.Entity.IntIdField.BuildEq(null, null, dataIntId))
                .First();

            if (data == null)
            {
                if (throwIfNotFound)
                {
                    throw new NotFoundException($"Can't found data {entityName}(IntId = {dataIntId}).");
                }
                return null;
            }

            token = data.GetToken(kernel);
            cache.Set(Transaction, data.DataIntKey, token, epoch);
            return token;
        }

        #endregion

        #endregion

        #region 加载数据（内部调用，根据参数设置，找不到数据时返回null，或抛出异常）

        /// <summary>
        /// 加载数据（内部调用，根据参数设置，找不到数据时返回null，或抛出异常）
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <param name="id"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        private Edata LoadImpl(string entityName, int entitySn, Comb id, bool throwIfNotFound, bool refresh = false)
        {
            CheckIsOpen();

            if (refresh)
            {
                // 强一致读取：先清掉该行及相关查询缓存，再从数据库读取
                Cache.RemoveByDataKey(new DataKey(entitySn, id));
            }

            EntityPersister persister = GetEntityPersister(entityName);
            Edata result = persister.Load(this, id);

            if (result == null)
            {
                if (throwIfNotFound)
                {
                    throw new NotFoundException(String.Format("Can't found data(Id = {0}.{1}[{2}]).", entityName, id, id.GetLocalDateTime()));
                }
                return null;
            }

            result.Status = DataStatus.Existing;
            return result;
        }

        /// <summary>
        /// 加载数据（内部调用，根据参数设置，找不到数据时返回null，或抛出异常）
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <param name="id"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        private async Task<Edata> LoadImplAsync(string entityName, int entitySn, Comb id, bool throwIfNotFound, bool refresh = false)
        {
            CheckIsOpen();

            if (refresh)
            {
                // 强一致读取：先清掉该行及相关查询缓存，再从数据库读取
                Cache.RemoveByDataKey(new DataKey(entitySn, id));
            }

            EntityPersister persister = GetEntityPersister(entityName);
            Edata result = await persister.LoadAsync(this, id);

            if (result == null)
            {
                if (throwIfNotFound)
                {
                    throw new NotFoundException(String.Format("Can't found data(Id = {0}.{1}[{2}]).", entityName, id, id.GetLocalDateTime()));
                }
                return null;
            }

            result.Status = DataStatus.Existing;
            return result;
        }

        #endregion

        #endregion

        #region 数据增删改

        #region 保存（Edata方式）

        /// <summary>
        /// 保存一个数据到数据库中
        /// </summary>
        /// <param name="data"></param>
        public int Save(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return SaveImpl(data, null);
        }

        /// <summary>
        /// 保存一个数据到数据库中，并对指定字段强制采用版本检查
        /// </summary>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合，仅在修改时生效</param>
        public int Save(Edata data, IEnumerable<string> checkVersionFieldNames)
        {
            ArgumentValidation.CheckNull(nameof(data), data);

            HashSet<string> names = null;
            if (checkVersionFieldNames != null)
            {
                names = new HashSet<string>();
                foreach (string fieldName in checkVersionFieldNames)
                {
                    // 只保留当前实体真实存在的字段，避免后续按“检查字段非空”误判 0 行冲突。
                    if (!String.IsNullOrEmpty(fieldName) && data.Entity.Fields.Contains(fieldName))
                    {
                        names.Add(fieldName);
                    }
                }
            }

            return SaveImpl(data, names);
        }

        #endregion

        #region 插入数据

        /// <summary>
        /// 插入全部查询结果（支持临时表作为插入目标表）
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="criteria"></param>
        public int Insert(string entityName, ICriteria criteria)
        {
            SchemaTable temporaryTable;
            if (temporaryTables.TryGetValue(entityName, out temporaryTable))
            {
                // 插入到临时表
                return InsertIntoTemporary(temporaryTable, criteria);
            }

            // 插入到普通表
            EntityPersister persister = GetEntityPersister(entityName);
            return persister.Insert(this, null, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 插入全部查询结果
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="fieldNames"></param>
        /// <param name="criteria"></param>
        public int Insert(string entityName, string[] fieldNames, ICriteria criteria)
        {
            EntityPersister persister = GetEntityPersister(entityName);
            return persister.Insert(this, fieldNames, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 批量插入数据
        /// </summary>
        /// <param name="table"></param>
        public void Insert(EdataTable table)
        {
            if (table.Entity.Tree != null && table.Count > 1)
            {
                List<Edata> sorted = table.Entity.Tree.SortForInsert(table);
                EdataTable ordered = new EdataTable(table.Entity, table.Count);
                foreach (Edata data in sorted)
                {
                    ordered.Add(data);
                }
                table = ordered;
            }

            EntityPersister persister = GetEntityPersister(table.EntityName);
            persister.BatchInsert(this, table);
        }

        #endregion

        #region 更新数据

        /// <summary>
        /// 更新指定数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public int Update(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return UpdateImpl(data, GetEntityPersister(data.EntityName), null);
        }

        /// <summary>
        /// 按条件更新目标数据（单条数据）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public int Update(DataKey dataKey, NameObjectCollection fieldNameValues, Expression condition)
        {
            EntityPersister persister = GetEntityPersister(dataKey);
            return persister.Update(this, dataKey.Id, fieldNameValues, condition);
        }

        /// <summary>
        /// 按条件更新目标数据（单条数据）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(DataKey dataKey, NameObjectCollection fieldNameValues, Expression condition)
        {
            EntityPersister persister = GetEntityPersister(dataKey);
            return await persister.UpdateAsync(this, dataKey.Id, fieldNameValues, condition);
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="entityAlias">待更新表别名</param>
        /// <param name="fieldNames">待更新的实体项名集合（应与criteria对齐）</param>
        /// <param name="criteria">实体获取接口</param>
        /// <returns></returns>
        public int Update(string entityAlias, string[] fieldNames, ICriteria criteria)
        {
            EntityPersister persister = GetEntityPersister(((CriteriaImpl) criteria).GetEntityNameByAlias(entityAlias));
            return persister.Update(this, entityAlias, fieldNames, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 批量更新当前查询的表
        /// </summary>
        /// <param name="fieldNames">待更新的实体项名集合（应与criteria对齐）</param>
        /// <param name="criteria">实体获取接口</param>
        /// <returns></returns>
        public int Update(string[] fieldNames, ICriteria criteria)
        {
            EntityPersister persister = GetEntityPersister(criteria.EntityName);
            return persister.Update(this, criteria.Alias, fieldNames, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 批量更新，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="fieldNames">待更新的实体项名集合（应与criteria对齐）</param>
        /// <param name="criteria">实体获取接口</param>
        /// <param name="returnFieldNames"></param>
        /// <returns></returns>
        public SimpleTable Update(string[] fieldNames, ICriteria criteria, string[] returnFieldNames)
        {
            EntityPersister persister = GetEntityPersister(criteria.EntityName);
            return persister.Update(this, criteria.Alias, fieldNames, (CriteriaImpl)criteria, returnFieldNames);
        }

        /// <summary>
        /// 异步批量更新，并返回更新数据的指定字段值
        /// </summary>
        /// <param name="fieldNames">待更新的实体项名集合（应与criteria对齐）</param>
        /// <param name="criteria">实体获取接口</param>
        /// <param name="returnFieldNames"></param>
        /// <returns></returns>
        public async Task<SimpleTable> UpdateAsync(string[] fieldNames, ICriteria criteria, string[] returnFieldNames)
        {
            EntityPersister persister = GetEntityPersister(criteria.EntityName);
            return await persister.UpdateAsync(this, criteria.Alias, fieldNames, (CriteriaImpl)criteria, returnFieldNames);
        }

        #endregion

        #region 删除数据

        #region 删除指定数据

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public int Delete(DataKey dataKey)
        {
            return Delete(dataKey, false);
        }

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="throwIfNotFound"></param>
        /// <returns></returns>
        public int Delete(DataKey dataKey, bool throwIfNotFound)
        {
            ArgumentValidation.CheckEmpty("dataKey", dataKey);
            return DeleteImpl(EntityConfigurator.Get(dataKey.EntitySn).Name, dataKey.EntitySn, dataKey.Id, throwIfNotFound);
        }

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        public int Delete(string entityName, Comb dataId)
        {
            return Delete(entityName, dataId, false);
        }

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="dataId"></param>
        /// <param name="throwIfNotFound"></param>
        public int Delete(string entityName, Comb dataId, bool throwIfNotFound)
        {
            ArgumentValidation.CheckEmpty("entityName", entityName);
            ArgumentValidation.CheckEmpty("dataId", dataId);
            return DeleteImpl(entityName, EntityConfigurator.Get(entityName).Sn, dataId, throwIfNotFound);
        }

        /// <summary>
        /// 删除指定数据（执行）
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <param name="dataId"></param>
        /// <param name="throwIfNotFound"></param>
        private int DeleteImpl(string entityName, int entitySn, Comb dataId, bool throwIfNotFound)
        {
            Edata data = LoadImpl(entityName, entitySn, dataId, throwIfNotFound);
            if (data == null)
            {
                return 0;
            }

            data.Status = DataStatus.Deleting;
            return SaveImpl(data, null);
        }

        #endregion

        #region 数据动作预报

        /// <summary>
        /// 预报即将删除的数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public void ForecastDeleting(DataKey dataKey)
        {
            Dictionary<Comb, DataKey> entityForecastDeletings;
            if (!forecastDeletings.TryGetValue(dataKey.EntitySn, out entityForecastDeletings))
            {
                entityForecastDeletings = new Dictionary<Comb, DataKey>();
                forecastDeletings.Add(dataKey.EntitySn, entityForecastDeletings);
            }
            entityForecastDeletings[dataKey.Id] = dataKey;
        }

        /// <summary>
        /// 取消预报将要删除的数据（用于在判断关联时进行排除）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public void UnforecastDeleting(DataKey dataKey)
        {
            Dictionary<Comb, DataKey> entityForecastDeletings;
            if (forecastDeletings.TryGetValue(dataKey.EntitySn, out entityForecastDeletings))
            {
                entityForecastDeletings.Remove(dataKey.Id);
            }
        }

        /// <summary>
        /// 是否存在数据的删除预报
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool HasForecastDeleting(DataKey dataKey)
        {
            Dictionary<Comb, DataKey> entityForecastDeletings;
            if (forecastDeletings.TryGetValue(dataKey.EntitySn, out entityForecastDeletings))
            {
                return entityForecastDeletings.ContainsKey(dataKey.Id);
            }
            return false;
        }

        /// <summary>
        /// 获取所有即将删除的数据标识集合
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<Comb> GetAllDeletings(string entityName)
        {
            Dictionary<Comb, DataKey> entityForecastDeletings;
            if (!forecastDeletings.TryGetValue(EntityConfigurator.Get(entityName).Sn, out entityForecastDeletings))
            {
                return new Comb[0];
            }
            return entityForecastDeletings.Keys;
        }

        #endregion

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="entityAlias"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public int Delete(string entityAlias, ICriteria criteria)
        {
            EntityPersister persister = GetEntityPersister(((CriteriaImpl) criteria).GetEntityNameByAlias(entityAlias));
            return persister.Delete(this, entityAlias, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 批量删除（删除当前正在查询的表）
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public int Delete(ICriteria criteria)
        {
            EntityPersister persister = GetEntityPersister(criteria.EntityName);
            return persister.Delete(this, criteria.Alias, (CriteriaImpl) criteria);
        }

        /// <summary>
        /// 删除所有获取到的数据
        /// </summary>
        /// <param name="criteriaImpl"></param>
        internal int BatchDelete(CriteriaImpl criteriaImpl)
        {
            int number = 0;

            EntityPersister entityPersister = GetEntityPersister(criteriaImpl.EntityName);
            if (entityPersister.HasIdentifier)
            {
                // 有标识的用标准删除方式
                foreach (Edata data in BatchFind(criteriaImpl))
                {
                    data.Status = DataStatus.Deleting;
                    SaveImpl(data, null);
                    number++;
                }
            }
            else
            {
                // 没有标识的实体的删除用批量删除方式
                entityPersister.Delete(this, criteriaImpl.Alias, criteriaImpl);
            }

            return number;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="persister"></param>
        /// <param name="values"></param>
        private static void CheckNullable(EntityPersister persister, object[] values)
        {
            EntityField[] fields = persister.Fields;

            for (int i = 0; i < values.Length; i++)
            {
                EntityField field = fields[i];
                if (!field.Nullable && values[i] == null)
                {
                    throw new QueryException(string.Format("Entity field({0}.{1})'s value is null.", field.Parent.Name, field.Name));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public void ClearUp(string entityName)
        {
            // 不支持特殊批量删除时，调用标准删除语句
            if (!Factory.Driver.IsSupportSpecialClearUp)
            {
                Delete(CreateCriteria(entityName));
                return;
            }

            EntityPersister persister = GetEntityPersister(entityName);
            IDbCommand command = Batcher.PrepareCommand(Factory.Driver.BuildSpecialClearUpSqlString(this, persister.TableName));
            string commandText = command.CommandText;
            try
            {
                Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to execute nonquery with sql: {commandText}", ex);
                throw new QueryException("Fail to execute nonquery.", ex);
            }
            finally
            {
                Batcher.CloseCommand(command);
            }
        }

        #endregion

        #region 内部方法 - 执行数据更新

        /// <summary>
        /// 保存一个数据到数据库中
        /// </summary>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合，仅在修改时生效</param>
        /// <returns></returns>
        private int SaveImpl(Edata data, ICollection<string> checkVersionFieldNames)
        {
            if (data.Entity.HasIdField && data.DataKey.IsEmpty)
            {
                throw new EaException(String.Format("Data(EntityName={0})'s id is empty.", data.EntityName));
            }

            CheckIsOpen();

            EntityPersister persister = GetEntityPersister(data.EntitySn);

            switch (data.Status)
            {
                case DataStatus.New:
                    return InsertImpl(data, persister);

                case DataStatus.Existing:
                    return UpdateImpl(data, persister, checkVersionFieldNames);

                case DataStatus.Deleting:
                    return DeleteImpl(data, persister, checkVersionFieldNames);

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 审核日志异常诊断（仅在实体编号异常时写入）
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="data"></param>
        /// <param name="persister"></param>
        private void DiagnoseAudit(string operation, Edata data, EntityPersister persister)
        {
            if (persister.Entity.Sn != 0 && data.EntitySn != 0 && data.EntitySn == persister.Entity.Sn)
            {
                return;
            }

            AuditDiagnose.Write("DaoImpl." + operation,
                $"EntityName={data.EntityName}; data.EntitySn={data.EntitySn}; persister.Entity.Sn={persister.Entity.Sn}; data.Entity.Sn={data.Entity.Sn}; DataStatus={data.Status}; DataId={data.Id}; TraceId={LogContext.Current.TraceId}; KernelId={LogContext.Current.KernelId}; Thread={Environment.CurrentManagedThreadId}{Environment.NewLine}{Environment.StackTrace}");
        }

        /// <summary>
        /// 执行新增
        /// </summary>
        /// <param name="data"></param>
        /// <param name="persister"></param>
        /// <returns></returns>
        private int InsertImpl(Edata data, EntityPersister persister)
        {
            InterceptorEventArgs eventArgs = new InterceptorEventArgs(data);
            if (!interceptor.OnInserting(this, eventArgs))
            {
                return 0;
            }

            object[] values = data.InternalGetValues();
            CheckNullable(persister, values);
            int rowsCount = persister.Insert(this, values, data);
            data.Saved = true;
            if (options.EnableAudit && persister.Entity.IsEnableLogger(true))
            {
                DiagnoseAudit(nameof(InsertImpl), data, persister);
                Logger.Audit(AuditEntry.ForData(new DataKey(persister.Entity.Sn, data.Id), AuditAction.Create, DataStatus.New, 1,
                    JsonUtil.Serialize(RunningContext.Kernel, data.ToKeyValuePairs()).ToString()));
            }

            interceptor.OnInserted(this, eventArgs);

            return rowsCount;
        }

        /// <summary>
        /// 执行更新
        /// </summary>
        /// <param name="data"></param>
        /// <param name="persister"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        /// <returns></returns>
        private int UpdateImpl(Edata data, EntityPersister persister, ICollection<string> checkVersionFieldNames)
        {
            if (!persister.HasIdentifier)
            {
                throw new NotSupportedException("Data has not identifier, can't update.");
            }

            Comb id = data.Id;

            InterceptorEventArgs eventArgs = new InterceptorEventArgs(data);
            if (!interceptor.OnUpdating(this, eventArgs))
            {
                return 0;
            }

            // 变化字段的检测，放在拦截器之后，以便将拦截器处理导致变化的数据也一并检测出来。
            // 如果放在拦截器之前的话，就可能导致拦截器中处理的字段的数据未被保存。
            bool[] dirties;
            if (!data.InternalTryGetDirties(out dirties))
            {
                return 0;
            }

            object[] values = data.InternalGetValues();
            CheckNullable(persister, values);
            int rowsCount = persister.Update(this, id, values, dirties, data, checkVersionFieldNames);
            if (rowsCount == 0)
            {
                // 配置了版本检查的实体或本次强制检查的字段：0 行意味着旧值已与数据库不一致，
                // 必须让调用方感知并重试，否则会静默丢失本次更新。
                if (persister.Entity.IsUpdatingWithCheckVersion
                    || (checkVersionFieldNames != null && checkVersionFieldNames.Count > 0))
                {
                    throw new ValidatingException($"更新{persister.Entity.Name}数据({id})时发生并发冲突：数据已被其他操作修改，请刷新后重试。");
                }

                Logger.Warn($"更新{persister.Entity.Name}数据({id})影响 0 行：数据可能已被删除，或更新条件不匹配。");
            }

            data.Saved = true;
            if (options.EnableAudit && persister.Entity.IsEnableLogger(true))
            {
                DiagnoseAudit(nameof(UpdateImpl), data, persister);
                Logger.Audit(AuditEntry.ForData(new DataKey(persister.Entity.Sn, data.Id), AuditAction.Update, DataStatus.Existing, 1,
                    JsonUtil.Serialize(RunningContext.Kernel, data.Diff()).ToString()));
            }

            interceptor.OnUpdated(this, eventArgs);

            return rowsCount;
        }

        /// <summary>
        /// 执行删除
        /// </summary>
        /// <param name="data"></param>
        /// <param name="persister"></param>
        /// <returns></returns>
        private int DeleteImpl(Edata data, EntityPersister persister, ICollection<string> checkVersionFieldNames = null)
        {
            InterceptorEventArgs eventArgs = new InterceptorEventArgs(data);
            if (!interceptor.OnDeleting(this, eventArgs))
            {
                return 0;
            }

            object[] values = data.InternalGetValues();
            int rowsCount;
            if (persister.HasIdentifier)
            {
                rowsCount = persister.Delete(this, data.Id, values, data, checkVersionFieldNames);
                if (rowsCount == 0
                    && checkVersionFieldNames != null
                    && checkVersionFieldNames.Count > 0)
                {
                    throw new ValidatingException($"删除{persister.Entity.Name}数据({data.Id})时发生并发冲突：数据已被其他操作修改，请刷新后重试。");
                }
                if (options.EnableAudit && persister.Entity.IsEnableLogger(true))
                {
                    DiagnoseAudit(nameof(DeleteImpl), data, persister);
                    Logger.Audit(AuditEntry.ForData(new DataKey(persister.Entity.Sn, data.Id), AuditAction.Delete, DataStatus.Deleting, 1, null));
                }
            }
            else
            {
                // 以所有字段为标识来组装删除语句
                rowsCount = persister.Delete(this, Comb.Empty, values, data, checkVersionFieldNames);
            }
            data.Saved = true;

            interceptor.OnDeleted(this, eventArgs);

            return rowsCount;
        }

        #endregion

        #endregion

        #region 使用标准查询

        /// <summary>
        /// 建立一个标准查询对象接口（不包含长数据）
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICriteria CreateCriteria(string entityName)
        {
            return CreateCriteria(entityName, false);
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(string entityName, bool includeLob)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, entityName, null, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="temporaryTableName">不为空表示从临时表中查询</param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(string entityName, string temporaryTableName, bool includeLob)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, entityName, temporaryTableName, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(ExpressionResource expressionResource, bool includeLob)
        {
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, expressionResource, null, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <param name="temporaryTableName">不为空表示从临时表中查询</param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(ExpressionResource expressionResource, string temporaryTableName, bool includeLob)
        {
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, expressionResource, temporaryTableName, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(ExpressionContext expressionContext, bool includeLob)
        {
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, expressionContext, null, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 建立一个标准查询对象接口
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="temporaryTableName">不为空表示从临时表中查询</param>
        /// <param name="includeLob">是否包含大数据</param>
        /// <returns></returns>
        public ICriteria CreateCriteria(ExpressionContext expressionContext, string temporaryTableName, bool includeLob)
        {
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, expressionContext, temporaryTableName, includeLob);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 针对内嵌查询创建查询对象接口
        /// </summary>
        /// <param name="inbuiltCriteria"></param>
        /// <returns></returns>
        internal ICriteria CreateCriteria(CriteriaImpl inbuiltCriteria)
        {
            CheckIsOpen();
            ICriteria criteria = new CriteriaImpl(this, inbuiltCriteria);
            criteriaList.Add(criteria);
            return criteria;
        }

        /// <summary>
        /// 获取层次型数据查询接口
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ITreeQuery CreateTree(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return new TreeQueryImpl(this, entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="includeSelectClause"></param>
        /// <returns></returns>
        internal SqlString GetSqlOfFind(CriteriaImpl criteria, bool includeSelectClause)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.GetSqlOfSelectStatement(this, includeSelectClause, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="includeSelectClause"></param>
        /// <param name="disableTableAlias"></param>
        /// <returns></returns>
        internal SqlString GetSqlOfFind(CriteriaImpl criteria, bool includeSelectClause, bool disableTableAlias)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria, new SqlOptions(disableTableAlias));
            return loader.GetSqlOfSelectStatement(this, includeSelectClause, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="disableTableAlias"></param>
        /// <returns></returns>
        internal SqlString GetSqlOfSelectWithoutFrom(CriteriaImpl criteria, bool disableTableAlias)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria, new SqlOptions(disableTableAlias));
            return loader.GetSqlOfSelectWithoutFrom(this, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="criteria"></param>
        internal void AddParameters(IDbCommand command, CriteriaImpl criteria)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            loader.AddParameters(runningContext, this, command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="includeSelection"></param>
        /// <returns></returns>
        internal QueryParameters CreateParameters(CriteriaImpl criteria, bool includeSelection)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.CreateQueryParameters(this, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        internal List<Edata> BatchFind(CriteriaImpl criteria)
        {
            return BatchFind(criteria, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal List<Edata> BatchFind(CriteriaImpl criteria, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.List(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="predicate"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal void ForEach(CriteriaImpl criteria, Predicate<Edata> predicate, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            loader.ForEach(this, predicate, viewCriteriaCreated);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        internal SimpleTable FindSimpleTable(CriteriaImpl criteria)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.Select(this, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal SimpleTable FindSimpleTable(CriteriaImpl criteria, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.Select(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        internal int Count(CriteriaImpl criteria, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.Count(this, viewCriteriaCreated);
        }

        /// <summary>
        /// 判断指定查询条件是否存在记录。
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        internal bool Exists(CriteriaImpl criteria)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.Exists(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <param name="includeNull"></param>
        /// <returns></returns>
        public List<T> ExecuteScalars<T>(CriteriaImpl criteria, Expression expression, bool includeNull)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.ExecuteScalars<T>(this, expression, includeNull);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal object ExecuteScalar(CriteriaImpl criteria, Expression expression)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.ExecuteScalar(this, expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expressions"></param>
        /// <returns></returns>
        internal object[] ExecuteScalar(CriteriaImpl criteria, Expression[] expressions)
        {
            CriteriaLoader loader = new CriteriaLoader(factory, GetEntityPersister(criteria), criteria);
            return loader.ExecuteScalar(this, expressions);
        }

        #endregion

        #region 临时表相关方法

        /// <summary>
        /// 获取临时表定义
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        internal bool TryGetTemporary(string tableName, out SchemaTable table)
        {
            return temporaryTables.TryGetValue(tableName, out table);
        }

        /// <summary>
        /// 注册临时表（系统会确保临时表已生成）
        /// </summary>
        /// <param name="table"></param>
        public bool RegisterTemporary(SchemaTable table)
        {
            ArgumentValidation.CheckNull("table", table);

            if (!table.IsTemporary)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Data_Engine_DaoImpl_RegisterTemporary_TableIsNotTemporary, table.Name));
            }

            // TODO: 这里应准确判断临时表是否存在
            if (temporaryTables.ContainsKey(table.Name))
            {
                return false;
            }

            // 执行表创建
            SqlString sqlString = table.BuildCreateSqlString(Factory.Driver, null, false);
            IDbCommand command = Batcher.PrepareCommand(sqlString);
            try
            {
                command.CommandType = CommandType.Text;
                Batcher.ExecuteNonQuery(command);
                temporaryTables.Add(table.Name, table);
                return true;
            }
            finally
            {
                Batcher.CloseCommand(command);
            }
        }

        /// <summary>
        /// 插入所有查询结果到指定临时表中
        /// </summary>
        /// <param name="table"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        private int InsertIntoTemporary(SchemaTable table, ICriteria criteria)
        {
#if DEBUG
            Debug.AssertIsNotNull(table);
            Debug.Assert(table.IsTemporary);
            Debug.AssertIsNotNull(criteria);
#endif

            try
            {
                CriteriaImpl criteriaImpl = (CriteriaImpl) criteria;

                SqlString queryString = criteriaImpl.GetSqlStringOfList(true);
                if (criteria.MaxResults > 0 && criteria.MaxResults < Int32.MaxValue)
                {
                    // 特殊处理限制记录条数的情况
                    queryString = Factory.Driver.GetLimitSqlString(queryString.Trim(), 0, criteria.MaxResults);
                }

                SqlString sqlString = GenerateInsertSelectString(table, queryString);
                IDbCommand command = Batcher.PrepareCommand(sqlString);
                criteriaImpl.AddParameters(command);
                try
                {
                    return Batcher.ExecuteNonQuery(command);
                }
                finally
                {
                    Batcher.CloseCommand(command);
                }
            }
            catch (Exception exception)
            {
                throw new QueryException(String.Format("Insert data into temporary table({0}) fail: ", table.Name), exception);
            }
        }

        /// <summary>
        /// 生成 INSERT INTO ... SELECT 子句
        /// </summary>
        /// <param name="table"></param>
        /// <param name="select"></param>
        /// <returns></returns>
        private SqlString GenerateInsertSelectString(SchemaTable table, SqlString select)
        {
            SqlStringOfInsertBuilder builder = new SqlStringOfInsertBuilder(Factory.Driver.GetTableNameSql(table));
            foreach (SchemaColumn column in table.Columns)
            {
                builder.AddColumn(column.Name, column.DataType);
            }
            return builder.ToSqlString(select);
        }

        #endregion

        #region 获取表信息

        /// <summary>
        /// 获取表信息
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public TableInfo GetTableInfo(string entityName)
        {
            EntityPersister entityPersister = GetEntityPersister(entityName);
            return Driver.GetTableInfo(this, entityPersister.TableName);
        }

        #endregion

        #region 直接执行SQL语句

        /// <summary>
        /// 直接执行SQL语句
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>受影响的行数</returns>
        public int ExecuteSql(string sql)
        {
            ArgumentValidation.CheckNull(nameof(sql), sql);

            IDbCommand command = null;
            try
            {
                command = Batcher.PrepareCommand(String.Empty);
                Driver.PrepareCommand(command, new SqlCommand.SqlString(sql));
                command.CommandType = CommandType.Text;
                return Batcher.ExecuteNonQuery(command);
            }
            finally
            {
                if (command != null)
                {
                    Batcher.CloseCommand(command);
                }
            }
        }

        #endregion

        #region 数据库连接处理

        /// <summary>
        /// 获取当前数据访问器的数据库连接对象。
        /// </summary>
        public IDbConnection Connection
        {
            get
            {
                if (connection == null)
                {
                    CheckIsOpen();

                    if (!connected)
                    {
                        connection = factory.OpenConnection();
                        connected = true;
                    }
                    else if (IsOpen)
                    {
                        throw new QueryException("Database has connected, can't connect again.");
                    }
                    else
                    {
                        throw new QueryException("Dao has closed.");
                    }
                }

                return connection;
            }
        }

        /// <summary>
        /// 是否已经打开
        /// </summary>
        public bool IsOpen
        {
            get { return !closed; }
        }

        /// <summary>
        /// 指定数据访问器是否已经连接
        /// </summary>
        public bool IsConnected
        {
            get { return connection != null || !connected; }
        }

        /// <summary>
        /// 断开数据库连接
        /// </summary>
        /// <returns></returns>
        public IDbConnection Disconnect()
        {
            CheckIsOpen();

            try
            {
                if (!connected)
                {
                    connected = true;
                    return null;
                }
                else
                {
                    if (connection == null)
                    {
                        throw new QueryException("Database connected is null, can't disconnect.");
                    }

                    if (batcher != null)
                    {
                        batcher.CloseCommands();
                    }

                    IDbConnection temp = connection;
                    connection = null;

                    if (needCloseConnection)
                    {
                        factory.CloseConnection(temp);
                        return null;
                    }
                    else
                    {
                        return temp;
                    }
                }
            }
            finally
            {
                if (!isCurrentTransaction)
                {
                    AfterTransactionCompletion(false);
                }
            }
        }

        /// <summary>
        /// 重新连接数据库
        /// </summary>
        public void Reconnect()
        {
            CheckIsOpen();

            if (IsConnected)
            {
                throw new QueryException("Dao has connected, can't connect again.");
            }

            connected = false;
            needCloseConnection = true;
        }

        /// <summary>
        /// 使用指定的数据库连接对象重新连接到数据源
        /// </summary>
        /// <param name="conn"></param>
        public void Reconnect(IDbConnection conn)
        {
            CheckIsOpen();

            if (IsConnected)
            {
                throw new QueryException("Dao has connected, can't connect again.");
            }

            connection = conn;
            needCloseConnection = false;
        }

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        /// <returns></returns>
        public IDbConnection Close()
        {
            try
            {
                if (connection == null)
                {
                    connected = false;
                    return null;
                }
                else
                {
                    return Disconnect();
                }
            }
            finally
            {
                Cleanup();
            }
        }

        #endregion

        #region 事务处理

        /// <summary>
        /// 开始进行事务处理
        /// </summary>
        /// <returns></returns>
        public ITransaction BeginTransaction()
        {
            CheckIsOpen();

            return BeginTransaction(IsolationLevel.Unspecified);
        }

        /// <summary>
        /// 开始进行事务处理
        /// </summary>
        /// <param name="isolationLevel">事务隔离级别</param>
        /// <returns></returns>
        public ITransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            CheckIsOpen();

            AdoTransaction tx = new AdoTransaction(this);
            tx.Begin(isolationLevel);

            transaction = tx;
            isCurrentTransaction = true;

            return transaction;
        }

        /// <summary>
        /// 获取当前数据访问器所关联的事务处理器
        /// </summary>
        public AdoTransaction Transaction
        {
            get { return transaction; }
        }

        /// <summary>
        /// 确保事务完成
        /// </summary>
        /// <param name="success"></param>
        public void AfterTransactionCompletion(bool success)
        {
            isCurrentTransaction = false;
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void Commit()
        {
            if (transaction != null)
            {
                transaction.Commit();
            }
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void Rollback()
        {
            if (transaction != null)
            {
                transaction.Rollback();
            }
        }

        /// <summary>
        /// 判断事务是否已经提交
        /// </summary>
        public bool WasCommitted
        {
            get { return transaction != null && transaction.Committed; }
        }

        /// <summary>
        /// 判断事务是否已经回滚
        /// </summary>
        public bool WasRolledBack
        {
            get { return transaction != null && transaction.Rollbacked; }
        }

        #endregion

        /// <summary>
        /// 任务管理器
        /// </summary>
        public IDaoTaskManager Tasks
        {
            get { return tasks; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal DaoTaskManager TasksImpl
        {
            get { return tasks; }
        }

        #region 数据执行器

        /// <summary>
        /// 数据库执行器
        /// </summary>
        public Batcher Batcher
        {
            get { return batcher; }
        }

        #endregion

        #region 释放非托管资源

        /// <summary>
        /// 
        /// </summary>
        ~DaoImpl()
        {
            try
            {
                Dispose(false);
            }
            catch (InvalidOperationException)
            {
            }
        }

        /// <summary>
        /// 执行与释放或重置非托管资源相关的应用程序定义的任务。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            // 防止Finalize调用
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (isDisposed)
            {
                return;
            }

            /*
             * 释放托管资源
             */
            if (disposing)
            {
                // 收回所有发出的Dao实例
                if (criteriaList != null)
                {
                    foreach (ICriteria criteria in criteriaList)
                    {
                        criteria.Disable();
                    }
                    criteriaList = null;
                }
                runningContext = null;
            }

            /*
             * 释放非托管资源
             */
            if (transaction != null)
            {
                transaction.Dispose();
            }

            if (batcher != null)
            {
                batcher.Dispose();
            }

            if (connection != null)
            {
                IDbConnection conn = connection;
                connection = null;
                if (conn.State == ConnectionState.Closed)
                {
                    Logger.Warn("Try dispose closed database connection!");
                }
                else
                {
                    if (needCloseConnection)
                    {
                        factory.CloseConnection(conn);
                    }
                }
            }

            tasks = null;

            Cleanup();
            isDisposed = true;
        }

        /// <summary>
        /// 清理对象
        /// </summary>
        private void Cleanup()
        {
            closed = true;
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 
        /// </summary>
        private void CheckIsOpen()
        {
            if (isDisposed || closed)
            {
                throw new ObjectDisposedException("dao", "Dao has closed or released.");
            }
        }

        [NonSerialized] private int latestPersisterSn = -1;
        [NonSerialized] private EntityPersister latestPersister;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        internal EntityPersister GetEntityPersister(string entityName)
        {
            int entitySn = EntityConfigurator.Get(entityName).Sn;
            if (latestPersisterSn != entitySn)
            {
                latestPersister = factory.GetPersister(EntityConfigurator.Get(entitySn).Name);
                latestPersisterSn = entitySn;
            }
            return latestPersister;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        internal EntityPersister GetEntityPersister(int entitySn)
        {
            if (latestPersisterSn != entitySn)
            {
                latestPersister = factory.GetPersister(EntityConfigurator.Get(entitySn).Name);
                latestPersisterSn = entitySn;
            }
            return latestPersister;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        internal EntityPersister GetEntityPersister(DataKey dataKey)
        {
            if (latestPersisterSn != dataKey.EntitySn)
            {
                latestPersister = factory.GetPersister(EntityConfigurator.Get(dataKey.EntitySn).Name);
                latestPersisterSn = dataKey.EntitySn;
            }
            return latestPersister;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        private EntityPersister GetEntityPersister(CriteriaImpl criteria)
        {
            return criteria.InbuiltCriteria != null ? GetEntityPersister(criteria.InbuiltCriteria) : GetEntityPersister(criteria.EntitySn);
        }

        #endregion
    }
}
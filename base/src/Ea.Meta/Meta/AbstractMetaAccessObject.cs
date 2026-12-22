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

using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Deployment;
using Ea.Expressive;
using Ea.Logging;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract partial class AbstractMetaAccessObject : IDisposable
    {
        internal const string ENTITY_XML_TEMPLATE =
            @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}"" IdFieldName=""Id"" Sn=""{1}"" TokenFieldName=""Path"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""Path"" DataType=""String(500)"" />
        <Field Name=""LCID"" DataType=""Int32""/>
        <Field Name=""Content"" DataType=""String(2147483647)"" />
        <Field Name=""Length"" DataType=""Int32"" />
        <Field Name=""Hash"" DataType=""String(32)"" />
        <Field Name=""Version"" DataType=""Int64"" />
    </Fields>
</Entity>
";
        private const string ENTITY_XML_TEMPLATE_HISTORY =
    @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}_history"" IdFieldName=""Id"" Sn=""2"" TokenFieldName=""Path"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""MetaId"" DataType=""Comb""/>
        <Field Name=""Path"" DataType=""String(500)"" />
        <Field Name=""LCID"" DataType=""Int32""/>
        <Field Name=""Content"" DataType=""String(2147483647)"" Nullable=""true"" />
        <Field Name=""Length"" DataType=""Int32"" />
        <Field Name=""Hash"" DataType=""String(32)"" />
        <Field Name=""Version"" DataType=""Int64"" />
    </Fields>
</Entity>
";
        private const string ENTITY_XML_TEMPLATE_VERSION =
    @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}_version"" IdFieldName=""Id"" Sn=""3"" TokenFieldName=""Comment"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""Version"" DataType=""Int64"" />
        <Field Name=""Comment"" DataType=""String(140)"" />
        <Field Name=""Author"" DataType=""String(30)"" />
        <Field Name=""DateTime"" DataType=""DateTime"" />
    </Fields>
</Entity>
";

        private const string ENTITY_XML_TEMPLATE_TRANSACTION =
    @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}_transaction"" IdFieldName=""Id"" Sn=""4"" TokenFieldName=""Comment"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""Comment"" DataType=""String(140)"" />
        <Field Name=""Author"" DataType=""String(30)"" />
        <Field Name=""DateTime"" DataType=""DateTime"" />
        <Field Name=""Status"" DataType=""Int32"" />
    </Fields>
</Entity>
";

        private const string ENTITY_XML_TEMPLATE_TRANSACTION_ITEM =
    @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}_transaction_item"" IdFieldName=""Id"" Sn=""5"" TokenFieldName=""Path"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""TransactionId"" DataType=""Comb""/>
        <Field Name=""MetaId"" DataType=""Comb""/>
        <Field Name=""Path"" DataType=""String(500)"" Unique=""true"" />
        <Field Name=""DateTime"" DataType=""DateTime"" />
    </Fields>
</Entity>
";

        private const string ENTITY_XML_TEMPLATE_STAGING =
    @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}_staging"" IdFieldName=""Id"" Sn=""6"" TokenFieldName=""Path"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""TransactionId"" DataType=""Comb""/>
        <Field Name=""MetaId"" DataType=""Comb""/>
        <Field Name=""Path"" DataType=""String(500)"" />
        <Field Name=""LCID"" DataType=""Int32""/>
        <Field Name=""Content"" DataType=""String(2147483647)"" Nullable=""true"" />
        <Field Name=""Length"" DataType=""Int32"" />
        <Field Name=""Hash"" DataType=""String(32)"" />
        <Field Name=""Version"" DataType=""Int64"" />
        <Field Name=""BaseVersion"" DataType=""Int64"" />
        <Field Name=""Operation"" DataType=""Int32"" />
        <Field Name=""ContentType"" DataType=""Int32"" />
    </Fields>
</Entity>
";

        // 单次加载数据量
        private const int ONE_LOAD_MAX = 100;

        private readonly MetaStoreType storeType;
        private readonly string entityName;
        private readonly string historyEntityName;
        private readonly string versionEntityName;
        private readonly string transactionEntityName;
        private readonly string transactionItemEntityName;
        private readonly string stagingEntityName;

        private readonly EntityConfigurator entityConfigurator;
        private readonly Entity entity;
        private readonly IDao dao;
        private bool isDisposed;
        private readonly string cacheKey;
        private readonly MetaCache emptyCache;
        private readonly bool permitRead;
        private readonly bool permitWrite;
        private readonly MetaItemContentCache contentCache;

        // 一次事务内的动作为一个版本
        private readonly long transactionVersion;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="storeType"></param>
        /// <param name="entityName"></param>
        protected AbstractMetaAccessObject(IRunningContext runningContext, DataConfigurationSection configurationSection, MetaStoreType storeType, string entityName)
        {
            this.storeType = storeType;
            this.entityName = entityName;
            historyEntityName = entityName + "_history";
            versionEntityName = entityName + "_version";
            transactionEntityName = entityName + "_transaction";
            transactionItemEntityName = entityName + "_transaction_item";
            stagingEntityName = entityName + "_staging";

            cacheKey = String.Concat("MetaCache ", storeType);
            emptyCache = new MetaCache(null, storeType, null);

            entityConfigurator = CreateConfigurator(runningContext, configurationSection, entityName);
            entity = entityConfigurator.Get(entityName);
            dao = entityConfigurator.DaoFactory.OpenDao(runningContext, null, new DaoOptions(false));

            //
            permitRead = true;
            permitWrite = true;

            // 缓存器
            string cacheObjectKey = $"Meta-{storeType}.db";
            contentCache = (MetaItemContentCache)runningContext.Kernel.ObjectPool.EnsureGet(cacheObjectKey, () =>
            {
                try
                {
                    return new MetaItemContentCache(Path.Combine(runningContext.Kernel.Properties.EraConfigDirectory, $"Meta-{storeType}.db"));
                }
                catch(IOException)
                {
                    return new MetaItemContentCache(Path.Combine(runningContext.Kernel.Properties.EraConfigDirectory, $"Meta-{storeType}_{Environment.ProcessId}.db"));
                }
            });

            transactionVersion = DateTimeUtil.PreciseNow().Ticks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private static EntityConfigurator CreateConfigurator(IRunningContext runningContext, DataConfigurationSection configurationSection, string entityName)
        {
            Entity entity = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE, entityName, 1));
            Entity entityAll = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE_HISTORY, entityName));
            Entity entityVersion = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE_VERSION, entityName));
            Entity entityTransaction = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE_TRANSACTION, entityName));
            Entity entityTransactionItem = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE_TRANSACTION_ITEM, entityName));
            Entity entityStaging = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE_STAGING, entityName));
            // 标记为元数据存储表，避免死循环
            entity.IsMetaStorage = entityAll.IsMetaStorage = entityVersion.IsMetaStorage = true;
            entityTransaction.IsMetaStorage = entityTransactionItem.IsMetaStorage = entityStaging.IsMetaStorage = true;

            // 暂存表建 (TransactionId, Path, Version) 联合唯一约束（即唯一索引）：
            // 既提升"按事务取暂存最新版本"的查询性能，也防止同一事务同一路径写入重复版本。
            EntityField stagingTransactionId = entityStaging.Fields[FIELD_STAGING_TRANSACTIONID];
            stagingTransactionId.Unique = true;
            stagingTransactionId.UniquePartners = new string[] { FIELD_STAGING_PATH, FIELD_STAGING_VERSION };

            EntityConfigurator entityConfigurator = new EntityConfigurator(runningContext, configurationSection, new Entity[] { entity, entityAll, entityVersion, entityTransaction, entityTransactionItem, entityStaging }, false, false);
            return entityConfigurator;
        }

        /// <summary>
        /// 同步数据架构
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entityName"></param>
        protected static void SynchronizeSchema(IRunningContext runningContext, DataConfigurationSection configurationSection, string entityName)
        {
            // 元数据存储表的唯一约束非常重要（例如占用表的 Path），不能依赖后台轮询任务
            // （EntityPollingJobExecutor 每次只建一条，且不保证被调度），这里在架构同步后立即建完。
            //
            // 注意：唯一约束的添加任务来自"建表前的库快照"与目标的差异对比，首次建表时该对比
            // 不会为新建的表产生约束任务；因此跑两轮——第一轮建表/改列，第二轮（表已存在）补齐约束。
            for (int round = 0; round < 2; round++)
            {
                EntityConfigurator entityConfigurator = CreateConfigurator(runningContext, configurationSection, entityName);
                entityConfigurator.SynchronizeSchema(runningContext, null, false);

                while (entityConfigurator.ExecuteOneSchemaUniqueAddition(runningContext, null))
                {
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected MetaStoreType StoreType
        {
            get { return storeType; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected string EntityName
        {
            get { return entityName; }
        }

        /// <summary>
        /// 开始事务
        /// </summary>
        /// <param name="isolationLevel"></param>
        /// <returns></returns>
        public ITransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            return new MetaAccessObjectTransaction(dao.BeginTransaction(dao.EntityConfigurator.DaoFactory.Driver.GetSupportableIsolationLevel(isolationLevel)), this);
        }

        #region 查询

        /// <summary>
        /// 查询符合条件的元数据
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public ICollection<MetaItem> Select(string localPath, MetaSearchDepth searchDepth, bool excludeSelf, ref PagingInfo pagingInfo, bool lazyLoad)
        {
            try
            {
                LogContext.SetIsDebugIgnore(true);
                return InnerSelect(localPath, excludeSelf, searchDepth, ref pagingInfo, lazyLoad);
            }
            catch (MetaDirtyException)
            {
                // 忽略元数据并发读取的异常，通过重新查询来修正错误
                ReleaseCache();
                return InnerSelect(localPath, excludeSelf, searchDepth, ref pagingInfo, lazyLoad);
            }
            finally
            {
                LogContext.SetIsDebugIgnore(false);
            }
        }

        #region 获取日志

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public ICollection<MetaLog> GetLogs(DateTime dateTimeMin, DateTime dateTimeMax, long versionMin, long versionMax, ref PagingInfo pagingInfo)
        {
            ICriteria criteria = dao.CreateCriteria(versionEntityName, false)
                .AddOrder(Order.Desc(FIELD_VERSION_VERSION));
            // 日期时间
            if (dateTimeMin > DateTimeType.Default.MinValue)
            {
                criteria.Add(VariableExpression.Ge(FIELD_VERSION_DATETIME, dateTimeMin));
            }
            if (dateTimeMax < DateTimeType.Default.MaxValue)
            {
                criteria.Add(VariableExpression.Le(FIELD_VERSION_DATETIME, dateTimeMax));
            }
            // 版本
            if (versionMin != long.MinValue)
            {
                criteria.Add(VariableExpression.Ge(FIELD_VERSION_VERSION, versionMin));
            }
            if (versionMax != long.MaxValue)
            {
                criteria.Add(VariableExpression.Le(FIELD_VERSION_VERSION, versionMax));
            }

            List<Edata> dataList = Inquiry.List(criteria, ref pagingInfo);
            List<MetaLog> logs = new List<MetaLog>(dataList.Count);
            foreach(Edata data in dataList)
            {
                logs.Add(new MetaLog(StoreType, 
                    data.Id,
                    data.GetInt64(FIELD_VERSION_VERSION),
                    data.GetString(FIELD_VERSION_AUTHOR),
                    data.GetDateTime(FIELD_VERSION_DATETIME),
                    data.GetString(FIELD_VERSION_COMMENT)));
            }
            return logs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public MetaLog GetLog(long version)
        {
            ICriteria criteria = dao.CreateCriteria(versionEntityName, false)
                .Add(VariableExpression.Eq(FIELD_VERSION_VERSION, version));

            Edata data = criteria.UniqueResult();
            return new MetaLog(StoreType,
                    data.Id,
                    data.GetInt64(FIELD_VERSION_VERSION),
                    data.GetString(FIELD_VERSION_AUTHOR),
                    data.GetDateTime(FIELD_VERSION_DATETIME),
                    data.GetString(FIELD_VERSION_COMMENT));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAllItemsByVersion(long version)
        {
            // 在历史版本中找
            ICriteria historyCriteria = dao.CreateCriteria(historyEntityName, false)
                .Add(VariableExpression.Eq(FIELD_VERSION, version))
                .AddOrder(Order.Asc(FIELD_PATH));
            List<MetaItem> items = new List<MetaItem>();
            historyCriteria.List().ForEach(data => items.Add(ToMetaItem(data)));
            items.Sort((item1, item2) => string.CompareOrdinal(item1.Path, item2.Path));
            return items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaId"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAllItemsByMetaId(Comb metaId)
        {
            // 在历史版本中找
            ICriteria historyCriteria = dao.CreateCriteria(historyEntityName, false)
                .Add(VariableExpression.Eq(FIELD_HISTORY_METAID, metaId))
                .AddOrder(Order.Desc(FIELD_VERSION));
            List<MetaItem> items = new List<MetaItem>();
            historyCriteria.List().ForEach(data => items.Add(ToMetaItem(data)));
            items.Sort((item1, item2) => string.CompareOrdinal(item1.Path, item2.Path));
            return items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MetaItem GetVersionedItem(Comb id)
        {
            ICriteria criteria = dao.CreateCriteria(historyEntityName, true)
                .Add(VariableExpression.Eq(Entity.DEFAULT_FIELD_ID, id));
            Edata data = criteria.UniqueResult();
            MetaItem metaItem = ToMetaItem(data);
            metaItem.SetContent(data.GetString(FIELD_CONTENT));
            return metaItem;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private MetaItem ToMetaItem(Edata data)
        {
            MetaItem metaItem = new MetaItem(StoreType,
                data.GetString(FIELD_PATH),
                data.EntityName == entityName ? data.GetComb(FIELD_ID): data.GetComb(FIELD_HISTORY_METAID),
                data.GetInt32(FIELD_LCID),
                null,
                data.GetString(FIELD_HASH),
                data.GetInt32(FIELD_LENGTH),
                data.GetInt64(FIELD_VERSION));
            if (data.EntityName == historyEntityName)
            {
                metaItem.HistoryId = data.Id;
            }
            return metaItem;
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 查询符合条件的元数据
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="searchDepth"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        private ICollection<MetaItem> InnerSelect(string localPath, bool excludeSelf, MetaSearchDepth searchDepth, ref PagingInfo pagingInfo, bool lazyLoad)
        {
            return Cache.GetAll(localPath, excludeSelf, searchDepth, ref pagingInfo, lazyLoad ? (Action<IEnumerable<MetaItem>>) null : BatchLoad);
        }

        #endregion

        #region 私有方法 - 批量加载元数据

        /// <summary>
        /// 批量载入元数据
        /// </summary>
        /// <param name="metaItems"></param>
        private void BatchLoad(IEnumerable<MetaItem> metaItems)
        {
            Dictionary<string, MetaItem> pathMap = new Dictionary<string, MetaItem>();
            Dictionary<Comb, MetaItem> idMap = new Dictionary<Comb, MetaItem>();
            foreach (MetaItem metaItem in metaItems)
            {
                if (!metaItem.IsLazyLoading)
                {
                    // 无需加载
                    continue;
                }

                // 优先使用标识方式加载，标识为空时使用路径方式加载
                if (metaItem.Id == Comb.Empty)
                {
                    pathMap.Add(metaItem.Path, metaItem);
                }
                else
                {
                    idMap.Add(metaItem.Id, metaItem);
                }

                // 每一百条启用一次查询，避免造成内存溢出的问题
                if (pathMap.Count >= ONE_LOAD_MAX)
                {
                    LoadAll(pathMap);
                    pathMap = new Dictionary<string, MetaItem>();
                }

                // 每一百条启用一次查询，避免造成内存溢出的问题
                if (idMap.Count >= ONE_LOAD_MAX)
                {
                    LoadAll(idMap);
                    idMap = new Dictionary<Comb, MetaItem>();
                }
            }

            if (pathMap.Count > 0)
            {
                LoadAll(pathMap);
            }
            if (idMap.Count > 0)
            {
                LoadAll(idMap);
            }
        }

        /// <summary>
        /// 批量载入元数据
        /// </summary>
        /// <param name="metaItems"></param>
        private void LoadAll(IDictionary<string, MetaItem> metaItems)
        {
            if (metaItems.Count == 0)
            {
                return;
            }

            ICriteria criteria = dao.CreateCriteria(EntityName, true).Add(VariableExpression.Eq(FIELD_LCID, 0));

            Expression or = null;
            foreach (string path in metaItems.Keys)
            {
                or = Expression.Or(or, VariableExpression.Eq(FIELD_PATH, path));
            }
            criteria.Add(or);

            List<Edata> list = criteria.List();
            if (list.Count != metaItems.Count)
            {
                // 避免待加载的数据悬空
                throw new MetaDirtyException();
            }

            foreach (Edata data in list)
            {
                string path = data.GetString(FIELD_PATH);
                MetaItem metaItem = metaItems[path];
                metaItem.SetContent(data.GetString(FIELD_CONTENT), false);
                Cache.ContentCache.Save(metaItem.Path, metaItem.Lcid, metaItem.Content, metaItem.Version);
            }
        }

        /// <summary>
        /// 批量载入元数据
        /// </summary>
        /// <param name="metaItems"></param>
        private void LoadAll(IDictionary<Comb, MetaItem> metaItems)
        {
            if (metaItems.Count == 0)
            {
                return;
            }

            ICriteria criteria = dao.CreateCriteria(EntityName, true).Add(VariableExpression.Eq(FIELD_LCID, 0));

            List<Expression> or = new List<Expression>();
            foreach (Comb id in metaItems.Keys)
            {
                or.Add(VariableExpression.Eq(FIELD_ID, id));
            }
            criteria.Add(Expression.Or(or));

            List<Edata> list = criteria.List();
            if (list.Count != metaItems.Count)
            {
                // 避免待加载的数据悬空
                throw new MetaDirtyException();
            }

            foreach (Edata data in list)
            {
                MetaItem metaItem = metaItems[data.DataKey.Id];
                metaItem.SetContent(data.GetString(FIELD_CONTENT), false);
                Cache.ContentCache.Save(metaItem.Path, metaItem.Lcid, metaItem.Content, metaItem.Version);
            }
        }

        #endregion

        /// <summary>
        /// 获取具有指定路径的元数据项（找不到时抛出异常）
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public MetaItem Get(string localPath, bool lazyLoad)
        {
            ArgumentValidation.CheckEmpty(nameof(localPath), localPath);

            try
            {
                LogContext.SetIsDebugIgnore(true);
                return GetByCache(localPath, lazyLoad);
            }
            catch (MetaDirtyException)
            {
                // 忽略元数据并发使用的异常，通过重新查询来修正错误
                ReleaseCache();
                return GetByCache(localPath, lazyLoad);
            }
            finally
            {
                LogContext.SetIsDebugIgnore(false);
            }
        }

        /// <summary>
        /// 通过缓存载入元数据项（找不到时抛出异常）
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        private MetaItem GetByCache(string localPath, bool lazyLoad)
        {
            MetaItem metaItem = Cache.Get(localPath);
            if (metaItem == null)
            {
                throw new MetaException(localPath);
            }

            if (metaItem.IsLazyLoading && !lazyLoad)
            {
                BatchLoad(new MetaItem[] {metaItem});
            }
            return metaItem;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaId"></param>
        /// <returns></returns>
        public MetaItem Get(Comb metaId)
        {
            Edata data = dao.Load(new DataKey(entity.Sn, metaId));
            return ToMetaItem(data).SetContent(data.GetString(FIELD_CONTENT));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public MetaItem GetPrevious(Comb metaId, long version)
        {
            ICriteria criteria = dao.CreateCriteria(historyEntityName, true)
                .Add(VariableExpression.Eq(FIELD_HISTORY_METAID, metaId))
                .Add(VariableExpression.Lt(FIELD_VERSION, version))
                .AddOrder(Order.Desc(FIELD_VERSION));
            Edata data = criteria.First();
            return data == null ? null : ToMetaItem(data).SetContent(data.GetString(FIELD_CONTENT));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <returns></returns>
        public bool Contains(string localPath, MetaSearchDepth searchDepth, bool excludeSelf)
        {
            ArgumentValidation.CheckEmpty(nameof(localPath), localPath);
            return Cache.Contains(localPath, searchDepth, excludeSelf);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localPath"></param>
        /// <returns></returns>
        public string GetFullHash(string localPath)
        {
            ArgumentValidation.CheckEmpty(nameof(localPath), localPath);
            return Cache.GetFullHash(localPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetTotal()
        {
            return Cache.GetTotal();
        }

        #endregion

        /// <summary>
        /// 轮询数据和资源（用于元数据导出）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public List<MetaItem> PollDataAndResource(IRunningContext runningContext,  ref PagingInfo pagingInfo)
        {
            ICriteria criteria = dao.CreateCriteria(EntityName, true)
                .AddOrder(Order.Asc(FIELD_PATH))
                .AddOrder(Order.Asc(FIELD_LCID));

            List<MetaItem> metaItems = new List<MetaItem>();
            foreach (Edata data in Inquiry.List(criteria, ref pagingInfo))
            {
                Comb id = data.Id;
                string path = data.GetString(FIELD_PATH);
                if (path == ApplicationPackage.DIC_META_PATH)
                {
                    // 不导出数字证书
                    continue;
                }

                int lcid = data.GetInt32(FIELD_LCID);
                string hash = data.GetString(FIELD_HASH);
                int length = data.GetInt32(FIELD_LENGTH);
                long version = data.GetInt64(FIELD_VERSION);
                MetaItem metaItem = new MetaItem(StoreType, path, id, lcid, null, hash, length, version);
                metaItem.Content = data.GetString(FIELD_CONTENT);
                metaItems.Add(metaItem);
            }
            return metaItems;
        }

        #region 更改

        /// <summary>
        /// 设置元数据项（修改或新增）
        /// </summary>
        /// <param name="metaItem"></param>
        public void Set(MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            Check(metaItem);
            InnerSet(metaItem, false);
        }

        /// <summary>
        /// 修改元数据项的路径
        /// </summary>
        /// <param name="oldPath"></param>
        /// <param name="newPath"></param>
        public void ChangePath(string oldPath, string newPath)
        {
            ArgumentValidation.CheckEmpty(nameof(oldPath), oldPath);
            ArgumentValidation.CheckEmpty(nameof(newPath), newPath);

            // 写前必锁：改路径同样属于直接修改元数据，原路径与新路径被活跃事务锁定时拒绝
            EnsureNotOccupied(oldPath);
            EnsureNotOccupied(newPath);

            List<Edata> all = dao.CreateCriteria(EntityName)
                .Add(VariableExpression.Eq(FIELD_PATH, oldPath))
                .List();
            if (all.Count == 0)
            {
                return;
            }

            try
            {
                foreach (Edata data in all)
                {
                    data[FIELD_PATH] = newPath;
                    data[FIELD_VERSION] = transactionVersion;
                    dao.Save(data);
                    InnerSaveToHistory(data);
                }
            }
            finally
            {
                ReleaseCache();
            }
        }

        /// <summary>
        /// 设置元数据项（修改或新增），仅用于直接维护元数据项时使用
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="ignoreReadOnly"></param>
        internal void Set(MetaItem metaItem, bool ignoreReadOnly)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            Check(metaItem);
            InnerSet(metaItem, ignoreReadOnly);
        }

        /// <summary>
        /// 设置元数据项（修改或新增）
        /// </summary>
        /// <param name="enumerable"></param>
        public void BatchAdd(IEnumerable<MetaItem> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            InnerBatchAdd(enumerable, false);
        }

        /// <summary>
        /// 设置元数据（修改或新增）
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="ignoreReadonly">是否忽略只读</param>
        public void BatchAdd(IEnumerable<MetaItem> enumerable, bool ignoreReadonly)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            InnerBatchAdd(enumerable, ignoreReadonly);
        }

        /// <summary>
        /// 删除指定路径下的符合要求的所有元数据
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        public void Remove(string localPath, int lcid)
        {
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            InnerRemove(localPath, lcid, false);
        }

        /// <summary>
        /// 删除指定路径下的符合要求的所有元数据，仅用于直接维护元数据时使用
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        /// <param name="ignoreReadOnly"></param>
        internal void Remove(string localPath, int lcid, bool ignoreReadOnly)
        {
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            InnerRemove(localPath, lcid, ignoreReadOnly);
        }

        /// <summary>
        /// 清空全部元数据
        /// </summary>
        public void ClearAll()
        {
            dao.ClearUp(EntityName);
            ReleaseCache();
        }

        #endregion

        #region 缓存

        /// <summary>
        /// 获取下一级路径，仅在支持缓存时可以调用
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        public List<string> GetNextLevels(string current)
        {
            return Cache.GetNextLevels(current);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetMaxVersion()
        {
            return Cache.GetMaxVersion();
        }

        /// <summary>
        /// 
        /// </summary>
        public void ReleaseCache()
        {
            dao.RunningContext.Kernel.ObjectPool.Release(cacheKey);
        }

        /// <summary>
        /// 缓存是否已存在（使用本方法可以避免在频繁更新数据时反复刷新缓存，影响更新速度）
        /// </summary>
        /// <returns></returns>
        protected bool CacheExists()
        {
            return dao.RunningContext.Kernel.ObjectPool.Contains(cacheKey);
        }

        /// <summary>
        /// 元数据项缓存
        /// </summary>
        protected MetaCache Cache
        {
            get
            {
                if (!PermitRead)
                {
                    return emptyCache;
                }

                Kernel kernel = dao.RunningContext.Kernel;
                if (DisableCacheForStaging())
                {
                    // 存在活跃变更事务（暂存内容可见）时禁用元数据缓存：
                    // 每次读取都从数据库重建（含暂存内容），避免缓存与暂存内容不一致
                    ReleaseCache();
                }
                return (MetaCache)kernel.ObjectPool.EnsureGet(cacheKey, () => CreateCache(kernel));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private MetaCache CreateCache(Kernel kernel)
        {
            List<MetaItem> items = new List<MetaItem>();
            foreach (Edata data in dao.CreateCriteria(EntityName, false)
                .AddOrder(Order.Asc(FIELD_PATH))
                .AddOrder(Order.Asc(FIELD_LCID))
                .List())
            {
                items.Add(new MetaItem(storeType, data.GetString(FIELD_PATH), data.Id, data.GetInt32(FIELD_LCID), null, data.GetString(FIELD_HASH), data.GetInt32(FIELD_LENGTH), data.GetInt64(FIELD_VERSION)));
            }

            MetaCache cache = new MetaCache(kernel, StoreType, contentCache).Initialize(items);
            // 叠加活跃事务的暂存（修订中）内容，使读取优先返回暂存版本
            AddStagedItems(cache);
            return cache;
        }

        #endregion

        #region 资源类方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public List<MetaItem> GetResources(string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, int lcid)
        {
            try
            {
                LogContext.SetIsDebugIgnore(true);
                return InnerGetResources(metaPath, searchDepth, excludeSelf, lcid);
            }
            finally
            {
                LogContext.SetIsDebugIgnore(false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        private List<MetaItem> InnerGetResources(string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, int lcid)
        {
            ICriteria criteria = dao.CreateCriteria(EntityName, true)
                .Add(VariableExpression.Eq(FIELD_LCID, lcid))
                .AddOrder(Order.Asc(FIELD_PATH));
            switch (searchDepth)
            {
                case MetaSearchDepth.Self:
                    criteria.Add(VariableExpression.Eq(FIELD_PATH, metaPath));
                    break;

                default:
                    if (excludeSelf)
                    {
                        criteria.Add(new LikeExpression(FIELD_PATH, LikeMatchMode.Start, metaPath + MetaUtil.PATH_SEPARATOR));
                    }
                    else
                    {
                        criteria.Add(Expression.Or(new LikeExpression(FIELD_PATH, LikeMatchMode.Start, metaPath + MetaUtil.PATH_SEPARATOR),
                                                   VariableExpression.Eq(FIELD_PATH, metaPath)));
                    }
                    break;
            }

            List<Edata> dataList = criteria.List();
            Dictionary<string, MetaItem> resources = new Dictionary<string, MetaItem>(StringComparer.OrdinalIgnoreCase);
            foreach (Edata data in dataList)
            {
                MetaItem metaItem = new MetaItem(StoreType, data.GetString(FIELD_PATH), lcid);
                metaItem.Content = data.GetString(FIELD_CONTENT);
                resources[metaItem.Path] = metaItem;
            }

            // 暂存资源（修订中的多语言显示名等）优先于正式资源，保证设计期能立即看到新字段/新实体的名称
            foreach (MetaItem stagedItem in GetActiveStagingItems())
            {
                if (stagedItem.Lcid != lcid || stagedItem.StagingOperation == MetaStagingOperation.Delete)
                {
                    continue;
                }

                bool matched;
                if (searchDepth == MetaSearchDepth.Self)
                {
                    matched = String.Equals(stagedItem.Path, metaPath, StringComparison.OrdinalIgnoreCase);
                }
                else if (String.Equals(stagedItem.Path, metaPath, StringComparison.OrdinalIgnoreCase))
                {
                    matched = !excludeSelf;
                }
                else
                {
                    matched = stagedItem.Path.StartsWith(metaPath + MetaUtil.PATH_SEPARATOR, StringComparison.OrdinalIgnoreCase);
                }

                if (matched)
                {
                    resources[stagedItem.Path] = stagedItem;
                }
            }

            return new List<MetaItem>(resources.Values);
        }

        #endregion

        #region 帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        protected void Check(MetaItem metaItem)
        {
            if (String.IsNullOrEmpty(metaItem.Path))
            {
                throw new ArgumentNullException("metaItem.Path");
            }
            if (metaItem.StoreType != StoreType)
            {
                throw new ArgumentOutOfRangeException("metaItem.StoreType", metaItem.StoreType, String.Format(Resources.Ex_Ea_Meta_AbstractMetaAccessObject_StoreTypeNotMatch, metaItem.Path, metaItem.StoreType, StoreType));
            }
        }

        /// <summary>
        /// 是否允许读取（比如进行基础级设计时仅允许读取基础级元数据）
        /// </summary>
        protected bool PermitRead
        {
            get { return permitRead; }
        }

        /// <summary>
        /// 是否允许写入（仅允许增删改当前的元数据项）
        /// </summary>
        protected bool PermitWrite
        {
            get { return permitWrite; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="forceWrite"></param>
        /// <returns></returns>
        private bool Writable(bool forceWrite)
        {
            return forceWrite || PermitWrite;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="forceWrite"></param>
        private void InnerBatchAdd(IEnumerable<MetaItem> enumerable, bool forceWrite)
        {
            if (!Writable(forceWrite))
            {
                return;
            }

            EdataTable dt = new EdataTable(entity);
            foreach (MetaItem metaItem in enumerable)
            {
                Edata data = ToEdata(metaItem);
                // 批量导入时，版本不变
                data[FIELD_VERSION] = metaItem.Version;
                data.Status = DataStatus.New;
                dt.Add(data);
            }

            dao.Insert(dt);
            ReleaseCache();
        }

        /// <summary>
        /// 内部使用的新增或写入元数据
        /// </summary>
        /// <param name="item"></param>
        /// <param name="forceWrite"></param>
        private void InnerSet(MetaItem item, bool forceWrite)
        {
            if (!Writable(forceWrite))
            {
                return;
            }

            if (!forceWrite)
            {
                // 写前必锁：目标元数据被活跃事务锁定时，拒绝直接修改
                EnsureNotOccupied(item.Path);
            }

            // 先尝试使用修改，不成功时再使用新增

            // 先尝试使用路径来更新
            ICriteria updateCriteria = dao.CreateCriteria(EntityName, true)
                .Add(VariableExpression.Eq(FIELD_PATH, item.Path))
                .Add(VariableExpression.Eq(FIELD_LCID, item.Lcid));
            int result = dao.Update(new string[] {FIELD_CONTENT, FIELD_LENGTH, FIELD_HASH, FIELD_VERSION},
                                            updateCriteria.AddSelect(new StringExpression(item.Content))
                                                .AddSelect(new Int32Expression(item.Length))
                                                .AddSelect(new StringExpression(item.Hash))
                                                .AddSelect(new Int64Expression(transactionVersion)));
            if (result == 1)
            {
                InnerSaveToHistory(item);
                // 修改的情况下只需要刷新缓存的Hash和版本，因为标识和路径都没有发生变化
                Cache.Refresh(item, transactionVersion);
                return;
            }

            if (result > 1)
            {
                throw new MetaException(String.Format(Resources.Ex_Ea_Meta_AbstractMetaAccessObject_UpdateUnexpected, item.Path, storeType, result));
            }

            // 影响记录数为零，则处理为新增
            Edata data = ToEdata(item);
            data.Status = DataStatus.New;
            dao.Save(data);
            InnerSaveToHistory(data);
            if (item.Lcid == 0)
            {
                ReleaseCache();
            }
            else
            {
                // 新增资源文本，只需刷新已有缓存即可
                Cache.Refresh(item, transactionVersion);
            }
        }

        /// <summary>
        /// 删除指定路径下的符合要求的所有元数据（包括附属资源）
        /// </summary>
        /// <param name="path"></param>
        /// <param name="lcid"></param>
        /// <param name="forceWrite"></param>
        private void InnerRemove(string path, int lcid, bool forceWrite)
        {
            if (!Writable(forceWrite))
            {
                return;
            }

            if (!forceWrite)
            {
                // 写前必锁：目标元数据被活跃事务锁定时，拒绝直接删除
                EnsureNotOccupied(path);
            }

            ICriteria criteria = dao.CreateCriteria(EntityName).Add(VariableExpression.Eq(FIELD_PATH, path));
            if (lcid != 0)
            {
                // 仅删除指定的文化区域资源
                criteria.Add(VariableExpression.Eq(FIELD_LCID, lcid));
            }

            List<Edata> dataList = criteria.List();
            foreach(Edata data in dataList)
            {
                data.SetStatus(DataStatus.Deleting);
                dao.Save(data);
                InnerDeleteToHistory(data);
            }

            // 删除动作本身也要反映到最高版本上（否则删掉最新项后最高版本会回退或停滞）。
            // 仅在实际删到主项（lcid == 0）时记录，删除附属资源不视为元数据删除。
            if (dataList.Count > 0 && lcid == 0)
            {
                RecordLatestDeleted(path);
            }

            ReleaseCache();
        }

        /// <summary>
        /// 记录最近删除的元数据路径
        /// </summary>
        /// <param name="localPath">被删除元数据项的路径</param>
        private void RecordLatestDeleted(string localPath)
        {
            if (String.IsNullOrEmpty(localPath) || localPath == MetaUtil.LATEST_DELETED_META_PATH)
            {
                // 删除标记项自身时不再重建，避免该项无法删除
                return;
            }

            // 复用已有标记项的标识（存在时），写入时按标识定位，避免依赖缓存反查
            Edata data = dao.CreateCriteria(EntityName, false)
                .Add(VariableExpression.Eq(FIELD_PATH, MetaUtil.LATEST_DELETED_META_PATH))
                .Add(VariableExpression.Eq(FIELD_LCID, 0))
                .First();

            MetaItem item = new MetaItem(StoreType, MetaUtil.LATEST_DELETED_META_PATH, data == null ? Comb.Empty : data.Id);
            item.SetContent(localPath);
            item.ContentType = MetaContentType.Plain;

            // 作为内部维护动作写入：跳过占用检查，与删除动作处于同一事务
            InnerSet(item, true);
        }

        #region 历史库

        /// <summary>
        /// 保存新增或修改到历史版本库中
        /// </summary>
        /// <param name="metaItem"></param>
        private void InnerSaveToHistory(MetaItem metaItem)
        {
            InnerSaveToHistory(metaItem.Id, metaItem.Path, metaItem.Lcid, metaItem.Content, metaItem.Length, metaItem.Hash);
        }

        /// <summary>
        /// 保存新增或修改到历史版本库中
        /// </summary>
        /// <param name="data"></param>
        private void InnerSaveToHistory(Edata data)
        {
            if (data.Status == DataStatus.Deleting)
            {
                InnerSaveToHistory(data.Id, data.GetString(FIELD_PATH), data.GetInt32(FIELD_LCID), null, 0, null);
            }
            else
            {
                InnerSaveToHistory(data.Id, data.GetString(FIELD_PATH), data.GetInt32(FIELD_LCID), data.GetString(FIELD_CONTENT), data.GetInt32(FIELD_LENGTH), data.GetString(FIELD_HASH));
            }
        }

        /// <summary>
        /// 保存删除到历史版本库中
        /// </summary>
        /// <param name="data"></param>
        private void InnerDeleteToHistory(Edata data)
        {
            InnerSaveToHistory(data.Id, data.GetString(FIELD_PATH), data.GetInt32(FIELD_LCID), null, 0, String.Empty);
        }

        /// <summary>
        /// 保存新增或修改到历史版本库中
        /// </summary>
        /// <param name="dataId"></param>
        /// <param name="path"></param>
        /// <param name="lcid"></param>
        /// <param name="content"></param>
        /// <param name="length"></param>
        /// <param name="hash"></param>
        private void InnerSaveToHistory(Comb dataId, string path, int lcid, string content, int length, string hash)
        {
            // 更新内容是根据Path，因此Id可能为空，因此这里从缓冲中确保获取真正的MetaId
            if (dataId.IsEmpty)
            {
                dataId = Get(path, true).Id;
            }

            ICriteria criteria = dao.CreateCriteria(historyEntityName, true)
                .Add(VariableExpression.Eq(FIELD_HISTORY_METAID, dataId))
                .Add(VariableExpression.Eq(FIELD_VERSION, transactionVersion));

            Edata existedHistory = criteria.UniqueResult();
            Edata history;
            if (existedHistory == null)
            {
                // 不存在
                history = new Edata(entityConfigurator.Get(historyEntityName));
                history.SetId(Comb.NewComb());
                history[FIELD_HISTORY_METAID] = dataId;
                history[FIELD_PATH] = path;
                history[FIELD_LCID] = lcid;
                history[FIELD_CONTENT] = content;
                history[FIELD_LENGTH] = length;
                history[FIELD_HASH] = hash;
                history[FIELD_VERSION] = transactionVersion;
            }
            else
            {
                // 已存在
                history = existedHistory;
                history[FIELD_PATH] = path;
                history[FIELD_LCID] = lcid;
                history[FIELD_CONTENT] = content;
                history[FIELD_LENGTH] = length;
                history[FIELD_HASH] = hash;
            }

            dao.Save(history);
            EnsureRecorderVersion();
        }

        #endregion

        #region 记录版本

        private bool versionHasRecordered;

        /// <summary>
        /// 确保记录版本
        /// </summary>
        private void EnsureRecorderVersion()
        {
            if (versionHasRecordered)
            {
                return;
            }

            versionHasRecordered = true;

            Edata data = new Edata(entityConfigurator.Get(versionEntityName));
            data.SetId(Comb.NewComb());
            data[FIELD_VERSION_VERSION] = transactionVersion;
            string comment = String.IsNullOrEmpty(transactionComment) ? dao.RunningContext.Comment : transactionComment;
            if (!String.IsNullOrEmpty(comment))
            {
                data[FIELD_VERSION_COMMENT] = comment;
            }
            data[FIELD_VERSION_AUTHOR] = Principal.Current?.Identity?.LoginName;
            data[FIELD_VERSION_DATETIME] = new DateTime(transactionVersion);
            dao.Save(data);
        }

        #endregion

        /// <summary>
        /// 转换 <see cref="MetaItem"/> 为 <see cref="Edata"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private Edata ToEdata(MetaItem item)
        {
            Edata data = new Edata(entityConfigurator.Get(entityName));
            data.SetId(item.Id != Comb.Empty ? item.Id : Comb.NewComb());
            data[FIELD_PATH] = item.Path;
            data[FIELD_LCID] = item.Lcid;
            data[FIELD_CONTENT] = item.Content;
            data[FIELD_LENGTH] = item.Content.Length;
            data[FIELD_HASH] = item.Hash;
            data[FIELD_VERSION] = transactionVersion;
            return data;
        }

        #endregion

        #region 释放非托管资源

        /// <summary>
        /// 
        /// </summary>
        ~AbstractMetaAccessObject()
        {
            Dispose(false);
        }

        /// <summary>
        /// 执行与释放或重置非托管资源相关的应用程序定义的任务。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    if (dao != null)
                    {
                        dao.Dispose();
                    }
                }
                isDisposed = true;
            }
        }

        #endregion

        public const string FIELD_ID = "Id";
        public const string FIELD_PATH = "Path";
        public const string FIELD_LCID = "LCID";
        public const string FIELD_CONTENT = "Content";
        public const string FIELD_HASH = "Hash";
        public const string FIELD_LENGTH = "Length";
        public const string FIELD_VERSION = "Version";

        public const string FIELD_HISTORY_METAID = "MetaId";

        public const string FIELD_VERSION_VERSION = "Version";
        public const string FIELD_VERSION_COMMENT = "Comment";
        public const string FIELD_VERSION_AUTHOR = "Author";
        public const string FIELD_VERSION_DATETIME = "DateTime";

        public const string FIELD_TRANSACTION_COMMENT = "Comment";
        public const string FIELD_TRANSACTION_AUTHOR = "Author";
        public const string FIELD_TRANSACTION_DATETIME = "DateTime";
        public const string FIELD_TRANSACTION_STATUS = "Status";

        public const string FIELD_ITEM_TRANSACTIONID = "TransactionId";
        public const string FIELD_ITEM_METAID = "MetaId";
        public const string FIELD_ITEM_PATH = "Path";
        public const string FIELD_ITEM_DATETIME = "DateTime";

        public const string FIELD_STAGING_TRANSACTIONID = "TransactionId";
        public const string FIELD_STAGING_METAID = "MetaId";
        public const string FIELD_STAGING_PATH = "Path";
        public const string FIELD_STAGING_LCID = "LCID";
        public const string FIELD_STAGING_CONTENT = "Content";
        public const string FIELD_STAGING_LENGTH = "Length";
        public const string FIELD_STAGING_HASH = "Hash";
        public const string FIELD_STAGING_VERSION = "Version";
        public const string FIELD_STAGING_OPERATION = "Operation";
        public const string FIELD_STAGING_CONTENTTYPE = "ContentType";
        public const string FIELD_STAGING_BASEVERSION = "BaseVersion";
    }
}
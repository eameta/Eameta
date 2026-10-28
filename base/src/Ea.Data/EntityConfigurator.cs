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

using Ea.Data.Driver;
using Ea.Data.Engine;
using Ea.Data.Properties;
using Ea.Data.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EntityConfigurator
    {
        /// <summary>
        /// 自定义实体SN的上限（自动生成的实体SN会超过这个上限）
        /// </summary>
        public const int ENTITY_SN_MAX = 80000;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public static int GetTreeSpreadSn(int sn)
        {
            return sn + ENTITY_SN_MAX;
        }

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly DataConfigurationSection configurationSection;
        private readonly Dictionary<string, Entity> entityDictionary;
        private readonly Dictionary<int, Entity> snEntities;
        private readonly DaoFactoryImpl daoFactory;
        private readonly EntityTagManager tagManager;
        readonly Stack<SchemaUniqueAddition> uniqueAdditions = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entities"></param>
        /// <param name="enableCache">启用缓存</param>
        /// <param name="enableTag">启用实体标签</param>
        public EntityConfigurator(IRunningContext runningContext, DataConfigurationSection configurationSection, IEnumerable<Entity> entities, bool enableCache, bool enableTag)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(configurationSection), configurationSection);
            ArgumentValidation.CheckNull(nameof(entities), entities);

            this.configurationSection = configurationSection;
            List<Entity> allEntities = new List<Entity>(entities);
            entityDictionary = new Dictionary<string, Entity>(allEntities.Count);
            snEntities = new Dictionary<int, Entity>(allEntities.Count);
            EnableCache = enableCache;
            daoFactory = new DaoFactoryImpl(AbstractDriver.Create(runningContext.Kernel, configurationSection.Type), this);

            // 执行处理器加载前方法
            foreach (IEntityConfiguratorHandler handler in GetHandlers(runningContext.Kernel))
            {
                IEnumerable<Entity> appendixs = handler.OnBeforeAdding(runningContext, configurationSection, entities, enableCache);
                allEntities.AddRange(appendixs);
            }

            // 加入实体
            foreach (Entity entity in allEntities)
            {
                try
                {
                    entityDictionary.Add(entity.Name, entity);
                    snEntities.Add(entity.Sn, entity);
                }
                catch (ArgumentException ex)
                {
                    Entity duplicated = snEntities[entity.Sn];
                    throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityConfigurator_SnDuplicated, entity.Name, entity.Sn, duplicated.Name), ex);
                }
            }

            // 初始化实体
            foreach (Entity entity in entityDictionary.Values)
            {
                try
                {
                    entity.Initialize(runningContext, this);
                }
                catch (Exception ex)
                {
                    throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_Entity_FailOnInitializing, entity.Name), ex);
                }
            }

            if (enableTag)
            {
                tagManager = new EntityTagManager(runningContext, this);
            }
            else
            {
                tagManager = new EntityTagManager();
            }

            // 后初始化实体，并注册到工厂
            foreach (Entity entity in entityDictionary.Values)
            {
                entity.PostInitialize(runningContext, this);
                if (entity.Fields.Count > 0)
                {
                    daoFactory.Register(entity);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataConfigurationSection ConfigurationSection
        {
            get { return configurationSection; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal DaoFactoryImpl DaoFactoryImpl
        {
            get { return daoFactory; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IDaoFactory DaoFactory
        {
            get { return daoFactory; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Entity> Entities
        {
            get { return entityDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool EnableCache
        {
            get;
            private set;
        }

        #region 执行一条新增字段唯一约束

        /// <summary>
        /// 执行一条新增字段唯一约束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="connection">数据库连接，可以为空</param>
        /// <returns>是否还有未执行约束</returns>
        public bool ExecuteOneSchemaUniqueAddition(IRunningContext runningContext, IDbConnection connection)
        {
            if (uniqueAdditions.Count == 0)
            {
                // 已执行完毕
                return false;
            }

            SchemaUniqueAddition uniqueAddition = uniqueAdditions.Pop();
            Entity entity = Get(uniqueAddition.EntityName);
            EntityField entityField = entity.Fields[uniqueAddition.FieldNames[0]];

            entityField.UniqueIsChecked = true;
            entityField.UniqueCheckedAt = DateTime.Now;

            try
            {
                using (IDao dao = daoFactory.OpenDao(runningContext, connection))
                {
                    AbstractDriver driver = DaoFactoryImpl.Driver;
                    EntityPersister entityPersister = daoFactory.GetPersister(entity.Name);

                    // 增加唯一约束
                    string sql = entityPersister.Table.BuildAddUniqueSqlString(driver, uniqueAddition.Name, uniqueAddition.FieldNames, null).ToString();
                    IDbCommand command = ((DaoImpl)dao).Batcher.PrepareCommand(sql);
                    command.CommandType = CommandType.Text;
                    ((DaoImpl)dao).Batcher.ExecuteNonQuery(command);

                    entityField.UniqueIsCreated = true;
                }
            }
            catch(Exception ex)
            {
                entityField.UniqueIsCreated = false;
                entityField.UniqueException = ex;

                Logger.Error(entity, $"Fail to create unique {uniqueAddition.Brief}.", ex);
            }

            return uniqueAdditions.Count > 0;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Entity Get(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            try
            {
                return entityDictionary[name];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityConfigurator_NotFoundByName, name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool TryGet(string name, out Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return entityDictionary.TryGetValue(name, out entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public Entity Get(int sn)
        {
            Entity entity;
            if (snEntities.TryGetValue(sn, out entity))
            {
                return entity;
            }
            throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityConfigurator_NotFoundBySn, sn));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool TryGet(int sn, out Entity entity)
        {
            return snEntities.TryGetValue(sn, out entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetNextSn()
        {
            int max = 0;
            foreach(Entity entity in entityDictionary.Values)
            {
                if (entity.Sn > ENTITY_SN_MAX)
                {
                    // 忽略自动生成的实体表的SN
                    continue;
                }
                max = Math.Max(max, entity.Sn);
            }
            return max + 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetNextName()
        {
            do
            {
                string name = TextSequence.Legibility.RandomFirstLetter(4);
                if (!entityDictionary.ContainsKey(name))
                {
                    return name;
                }
            } while (true);
        }

        /// <summary>
        /// 标签管理器
        /// </summary>
        public EntityTagManager TagManager
        {
            get => tagManager;
        }

        /// <summary>
        /// 准备实体表的数据
        /// </summary>
        /// <param name="runningContext"></param>
        public void PrepareDataOfEntities(IRunningContext runningContext)
        {
            foreach(Entity entity in Entities)
            {
                PrepareDataOfEntity(runningContext, entity);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        private void PrepareDataOfEntity(IRunningContext runningContext, Entity entity)
        {
            if (entity.Type == EntityType.View)
            {
                return;
            }

            EntityTree tree = entity.Tree;
            if (tree != null && tree.Spread)
            {
                // 确保展开表有数据
                if (runningContext.Actuator<IDao>().RoughCount(tree.GetSpreadEntityName()) == 0)
                {
                    tree.RecalculateSpread(runningContext.Actuator<IDao>());
                }
            }
        }

        #region 架构同步

        /// <summary>
        /// 同步数据架构
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="connection">数据库连接，可以为空</param>
        /// <param name="includeLoss"></param>
        public void SynchronizeSchema(IRunningContext runningContext, IDbConnection connection, bool includeLoss)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            SchemaDatabaseDifference databaseDifference;
            using (IDao dao = daoFactory.OpenDao(runningContext, connection))
            {
                databaseDifference = new SchemaDatabaseDifference(dao);
            }

            using (IDao dao = daoFactory.OpenDao(runningContext, connection))
            {
                databaseDifference.SynchronizeSchema(dao, includeLoss);
            }

            // 收集全部新增字段唯一约束
            foreach(SchemaTableDifference tableDifference in databaseDifference.Tables)
            {
                if (tableDifference.HasUniqueAddition())
                {
                    foreach(SchemaUniqueAddition sua in tableDifference.GetUniqueAdditions())
                    {
                        uniqueAdditions.Push(sua);
                    }
                }
            }
        }

        /// <summary>
        /// 是否存在数据表模型和物理表架构有损性不一致
        /// </summary>
        /// <returns></returns>
        public bool HasSchemaLossInequality()
        {
            foreach(Entity entity in Entities)
            {
                if (entity.IsSchemaLossInequality)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 处理器

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static IEnumerable<IEntityConfiguratorHandler> GetHandlers(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<Handlers>(() => new Handlers(kernel));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Handlers : IEnumerable<IEntityConfiguratorHandler>
        {
            readonly ICollection<IEntityConfiguratorHandler> handlers;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public Handlers(Kernel kernel)
            {
                handlers = kernel.Extension.CreateInstances<IEntityConfiguratorHandler>();
            }

            public IEnumerator<IEntityConfiguratorHandler> GetEnumerator()
            {
                return handlers.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return handlers.GetEnumerator();
            }
        }

        #endregion
    }
}
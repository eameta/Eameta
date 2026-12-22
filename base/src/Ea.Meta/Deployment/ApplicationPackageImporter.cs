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
using System.Reflection;
using Ea.Data;
using Ea.Data.Schema;
using Ea.Json;
using Ea.Meta;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ApplicationPackageImporter
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ApplicationPackageImportProgress progress;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storageId"></param>
        public ApplicationPackageImporter(Comb importId)
        {
            ImportId = importId;
            progress = new ApplicationPackageImportProgress();
        }

        /// <summary>
        /// 导入标识（可用于为进度文件存放提供位置）
        /// </summary>
        public Comb ImportId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public ApplicationPackageImportProgress Progress
        {
            get { return progress; }
        }

        /// <summary>
        /// 是否存在数据架构损失
        /// </summary>
        public bool IsIncludSchemaLoss
        {
            get;
            set;
        }

        /// <summary>
        /// 执行导入动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="applicationPackage"></param>
        public void Execute(IRunningContext runningContext, ApplicationPackage applicationPackage)
        {
            Kernel kernel = runningContext.Kernel;

            try
            {
                Progress.EnqueueLog("开始导入");

                // 存放进度文件
                MetaPersistence persistence = new MetaPersistence(runningContext, applicationPackage.BaseDirectory);
                // 基础级元数据
                Progress.EnqueueLog("导入基础级元数据");
                ImportMeta(runningContext, applicationPackage, persistence, MetaStoreType.Basic);

                // 行业级元数据
                if ((applicationPackage.Summary.MetaModelSource & MetaModelSource.Special) > 0)
                {
                    Progress.EnqueueLog("导入行业级元数据");
                    ImportMeta(runningContext, applicationPackage, persistence, MetaStoreType.Special);
                }
                else
                {
                    Progress.EnqueueLog("跳过导入行业级元数据");
                }

                // 实施级元数据
                if ((applicationPackage.Summary.MetaModelSource & MetaModelSource.Implement) > 0)
                {
                    Progress.EnqueueLog("导入实施级元数据");
                    ImportMeta(runningContext, applicationPackage, persistence, MetaStoreType.Implement);
                }
                else
                {
                    Progress.EnqueueLog("跳过导入实施级元数据");
                }

                // 数据架构同步
                SynchronizeSchema(runningContext);

                // 导入常量数据
                Progress.EnqueueLog("导入常量数据");
                foreach (int entitySn in persistence.GetConstEntitySns(runningContext))
                {
                    AddConst(runningContext, persistence, entitySn);
                }

                // 导入初始数据
                Progress.EnqueueLog("导入初始数据");
                foreach (int entitySn in persistence.GetInitialEntitySns(runningContext))
                {
                    AddInitial(runningContext, persistence, entitySn);
                }

                Progress.IsSuccess = true;
            }
            catch(Exception ex)
            {
                Progress.EnqueueLog(String.Format("导入发生异常。{0}{1}", Environment.NewLine, EaException.MessageAndStack(ex)));
            }
            finally
            {
                Progress.EnqueueLog("导入结束");
                Progress.IsCompleted = true;

                // 先把进度写入文件，再释放内核：内核释放后临时目录会被清理，
                // 进度文件写不进去时，后续轮询会一直读不到“已完成”状态。
                try
                {
                    Progress.WriteToFile(kernel, ImportId);
                }
                catch(Exception ex)
                {
                    Logger.Error($"Write import progress \"{ImportId}\" error.", ex);
                }
                finally
                {
                    // 重启平台：整个导入流程只在这里释放一次内核，且必须在进度落盘之后
                    try
                    {
                        kernel.Release(true);
                    }
                    catch(Exception ex)
                    {
                        Logger.Error("Release kernel after import error.", ex);
                    }
                }
            }
        }

        #region 导入元数据

        /// <summary>
        /// 导入元数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="applicationPackage"></param>
        /// <param name="persistence"></param>
        /// <param name="storeType"></param>
        private void ImportMeta(IRunningContext runningContext, ApplicationPackage applicationPackage, MetaPersistence persistence, MetaStoreType storeType)
        {
            Kernel kernel = runningContext.Kernel;
            IMetaStorage metaStorage = MetaUtil.GetStorage(kernel, storeType);
            metaStorage.Clear(runningContext);
            PagingInfo.Page(100,
                delegate(PagingInfo pagingInfo)
                    {
                        ICollection<MetaItem> metaItems = persistence.List(runningContext, storeType, ref pagingInfo);
                        runningContext.Transact(metaStorage.CreateBatchAdd(metaItems));
                        Progress.EnqueueLog($"导入第{pagingInfo.FirstItemIndex + 1}至{pagingInfo.FirstItemIndex + metaItems.Count}条，完成{(pagingInfo.FirstItemIndex + metaItems.Count) / Convert.ToDecimal(pagingInfo.ItemCount):P}");
                        return pagingInfo;
                    });
        }

        #endregion

        #region 数据架构同步

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="applicationPackage"></param>
        /// <returns></returns>
        public SchemaDatabaseDifference GetSchemaDatabaseDifference(IRunningContext runningContext, ApplicationPackage applicationPackage)
        {
            MetaPersistence persistence = new MetaPersistence(runningContext, applicationPackage.BaseDirectory);

            Dictionary<string, MetaItem> entityMetaItems = new Dictionary<string, MetaItem>();
            if ((applicationPackage.Summary.MetaModelSource & MetaModelSource.Basic) > 0)
            {
                foreach (MetaItem metaItem in GetEntities(runningContext, applicationPackage, persistence, MetaStoreType.Implement))
                {
                    entityMetaItems.Add(metaItem.Name, metaItem);
                }
            }
            if ((applicationPackage.Summary.MetaModelSource & MetaModelSource.Special) > 0)
            {
                foreach (MetaItem metaItem in GetEntities(runningContext, applicationPackage, persistence, MetaStoreType.Special))
                {
                    if (!entityMetaItems.ContainsKey(metaItem.Name))
                    {
                        entityMetaItems.Add(metaItem.Name, metaItem);
                    }
                }
            }
            if ((applicationPackage.Summary.MetaModelSource & MetaModelSource.Special) > 0)
            {
                foreach (MetaItem metaItem in GetEntities(runningContext, applicationPackage, persistence, MetaStoreType.Basic))
                {
                    if (!entityMetaItems.ContainsKey(metaItem.Name))
                    {
                        entityMetaItems.Add(metaItem.Name, metaItem);
                    }
                }
            }

            List<Entity> entities = new List<Entity>();
            foreach(MetaItem metaItem in entityMetaItems.Values)
            {
                entities.Add(XmlUtil.Deserialize<Entity>(runningContext.Kernel, metaItem.Content));
            }

            EntityConfigurator entityConfigurator = new EntityConfigurator(runningContext, DataConfigurationSection.GetCurrent(), entities, false, false);
            // 这里只能通过这种方式获取IDao，避免触发元数据的错误
            using IDao dao = entityConfigurator.DaoFactory.OpenDao(runningContext);
            return new SchemaDatabaseDifference(dao, entityConfigurator);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="applicationPackage"></param>
        /// <param name="persistence"></param>
        /// <param name="storeType"></param>
        /// <returns></returns>
        private List<MetaItem> GetEntities(IRunningContext runningContext, ApplicationPackage applicationPackage, MetaPersistence persistence, MetaStoreType storeType)
        {
            return persistence.GetChildren(runningContext, storeType, Entity.META_PATH_ROOT);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private void SynchronizeSchema(IRunningContext runningContext)
        {
            Progress.EnqueueLog("同步数据架构");
            runningContext.ReleaseService<IEntityService>();
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            entityConfigurator.SynchronizeSchema(runningContext, null, true);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="persistence"></param>
        /// <param name="entitySn"></param>
        private void AddConst(IRunningContext runningContext, MetaPersistence persistence, int entitySn)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(entitySn);
            List<string> contents = persistence.GetConstContents(runningContext, entitySn);
            string comment = $"正在导入表{entity.Name}的{contents.Count}条数据";
            Progress.EnqueueLog(comment);

            runningContext.Transact(comment, trc =>
            {
                IDao dao = trc.Actuator<IDao>();
                // 清空
                dao.ClearUp(entity.Name);
                // 添加全部
                EdataTable dt = new EdataTable(entity, contents.Count);
                foreach (string content in contents)
                {
                    Edata data = new Edata(entity);
                    JsonObject json = JsonNode.Parse(content).AsObject();
                    data.LoadJson(runningContext.Kernel, json, true);
                    dt.Add(data);
                }
                dao.Insert(dt);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="persistence"></param>
        /// <param name="entitySn"></param>
        private void AddInitial(IRunningContext runningContext, MetaPersistence persistence, int entitySn)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(entitySn);
            List<string> contents = persistence.GetInitialContents(runningContext, entitySn);

            runningContext.Transact($"处理导入初始数据表{entity.Name}。", trc =>
            {
                IDao dao = trc.Actuator<IDao>();
                // 表不为空时，跳过
                if (dao.Count(entity.Name) > 0)
                {
                    // 跳过
                    Progress.EnqueueLog($"跳过导入初始数据表{entity.Name}（当前表非空）");
                    return;
                }

                Progress.EnqueueLog($"正在导入表{entity.Name}的{contents.Count}条数据");
                // 添加全部
                EdataTable dt = new EdataTable(entity, contents.Count);
                foreach (string content in contents)
                {
                    Edata data = new Edata(entity);
                    JsonObject json = JsonNode.Parse(content).AsObject();
                    data.LoadJson(runningContext.Kernel, json, true);
                    dt.Add(data);
                }
                dao.Insert(dt);
            });
        }
    }
}

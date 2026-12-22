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
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Ea.Data;
using Ea.Data.Source;
using Ea.Globalization;
using Ea.Meta;
using Ea.Properties;
using Ea.Security;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class MetaUtil
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        private static readonly Regex MetaPathRegex = new Regex(@"^(!?[\-_a-zA-Z0-9]+\\)*[\-_a-zA-Z0-9]+$", RegexOptions.Compiled);

        /// <summary>
        /// 
        /// </summary>
        private static readonly Regex MetaPathSegmentRegex = new Regex(@"^[\-_a-zA-Z0-9]+$", RegexOptions.Compiled);

        /// <summary>
        /// 
        /// </summary>
        private static readonly Regex SecondaryMetaModelPathRegex = new Regex(@"^([_a-zA-Z][_a-zA-Z0-9]*(\[[_a-zA-Z0-9][\-_a-zA-Z0-9]*\])?\\)*[_a-zA-Z][_a-zA-Z0-9]*(\[[_a-zA-Z0-9][\-_a-zA-Z0-9]*\])?$", RegexOptions.Compiled);

        /// <summary>
        /// 
        /// </summary>
        private static readonly Regex SecondaryMetaModelPathPropertyIndexRegex = new Regex(@"^[_a-zA-Z0-9][\-,_a-zA-Z0-9]*$", RegexOptions.Compiled);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <returns></returns>
        public static MetaModelSource ToModelSource(MetaStoreType storeType)
        {
            switch (storeType)
            {
                case MetaStoreType.Basic:
                    return MetaModelSource.Basic;

                case MetaStoreType.Special:
                    return MetaModelSource.Special;

                case MetaStoreType.Implement:
                    return MetaModelSource.Implement;

                case MetaStoreType.None:
                    return MetaModelSource.None;

                default:
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_StoreTypeCannotConvertToMetaModelSource, storeType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <returns></returns>
        public static MetaStoreType ToCurrentStoreType(MetaModelSource source)
        {
            if ((source & MetaModelSource.Implement) > 0)
            {
                return MetaStoreType.Implement;
            }
            if ((source & MetaModelSource.Special) > 0)
            {
                return MetaStoreType.Special;
            }
            if ((source & MetaModelSource.Basic) > 0)
            {
                return MetaStoreType.Basic;
            }
            return MetaStoreType.None;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="storeType"></param>
        /// <returns></returns>
        public static IMetaStorage GetStorage(Kernel kernel, MetaStoreType storeType)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return MetaStorageManager.GetManager(kernel).Get(storeType);
        }

        /// <summary>
        /// 判断元数据是否为空（只要判断基础级元数据是否为空即可）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static bool IsEmpty(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return GetStorage(runningContext.Kernel, MetaStoreType.Basic).GetTotal(runningContext) == 0;
        }

        #region 获取单个元数据项

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <returns></returns>
        public static MetaItem Get(IRunningContext runningContext, MetaStoreType storeType, string localPath)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).Get(runningContext, localPath, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public static MetaItem Get(IRunningContext runningContext, MetaStoreType storeType, string localPath, bool lazyLoad)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).Get(runningContext, localPath, lazyLoad);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, MetaStoreType storeType, string localPath, out MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).TryGet(runningContext, localPath, false, out metaItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, MetaStoreType storeType, string localPath, bool lazyLoad, out MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).TryGet(runningContext, localPath, lazyLoad, out metaItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="localPath"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, string localPath, out MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            return InnerTryGet(runningContext, localPath, false, out metaItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        private static bool InnerTryGet(IRunningContext runningContext, string localPath, bool lazyLoad, out MetaItem metaItem)
        {
            MetaStorageManager manager = MetaStorageManager.GetManager(runningContext.Kernel);

            metaItem = null;

            // Implement
            MetaItem implementItem;
            if (manager.Get(MetaStoreType.Implement).TryGet(runningContext, localPath, lazyLoad, out implementItem))
            {
                metaItem = implementItem;
            }

            // Special
            MetaItem specialItem;
            if (manager.Get(MetaStoreType.Special).TryGet(runningContext, localPath, lazyLoad, out specialItem))
            {
                if (metaItem == null)
                {
                    metaItem = specialItem;
                }
                metaItem.AddSource(MetaModelSource.Special);
            }

            // Basic
            MetaItem basicItem;
            if (manager.Get(MetaStoreType.Basic).TryGet(runningContext, localPath, lazyLoad, out basicItem))
            {
                if (metaItem == null)
                {
                    metaItem = basicItem;
                }
                metaItem.AddSource(MetaModelSource.Basic);
            }

            return metaItem != null;
        }

        #endregion

        #region 按次序获取单个元数据的多级元数据

        /// <summary>
        /// 按次序获取单个元数据的多级元数据，找不到时返回空值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="localPath"></param>
        /// <param name="lazyLoad"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static bool TryGetEvery(IRunningContext runningContext, string localPath, bool lazyLoad, out MetaItem metaItem)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("localPath", localPath);

            MetaStorageManager manager = MetaStorageManager.GetManager(runningContext.Kernel);
            metaItem = null;

            // 实施级
            MetaItem implement;
            if (manager.Get(MetaStoreType.Implement).TryGet(runningContext, localPath, lazyLoad, out implement))
            {
                metaItem = implement;
            }

            // 行业级
            MetaItem special;
            if (manager.Get(MetaStoreType.Special).TryGet(runningContext, localPath, lazyLoad, out special))
            {
                if (metaItem != null)
                {
                    metaItem.AddSource(MetaModelSource.Special);
                }
                else
                {
                    metaItem = special;
                }
            }

            // 基础级
            MetaItem basic;
            if (manager.Get(MetaStoreType.Basic).TryGet(runningContext, localPath, lazyLoad, out basic))
            {
                if (metaItem != null)
                {
                    metaItem.AddSource(MetaModelSource.Basic);
                }
                else
                {
                    metaItem = basic;
                }
            }

            return metaItem != null;
        }

        #endregion

        #region 批量获取元数据项

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <returns></returns>
        public static ICollection<MetaItem> GetChildren(IRunningContext runningContext, MetaStoreType storeType, string localPath)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("localPath", localPath);
            PagingInfo pagingInfo = null;
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).GetAll(runningContext, localPath, MetaSearchDepth.Children, true, ref pagingInfo, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public static ICollection<MetaItem> GetAll(IRunningContext runningContext, MetaStoreType storeType, string localPath, MetaSearchDepth searchDepth, bool excludeSelf, PagingInfo pagingInfo, bool lazyLoad)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("localPath", localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).GetAll(runningContext, localPath, searchDepth, excludeSelf, pagingInfo, lazyLoad);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public static ICollection<MetaItem> GetAll(IRunningContext runningContext, MetaStoreType storeType, string localPath, MetaSearchDepth searchDepth, bool excludeSelf, ref PagingInfo pagingInfo, bool lazyLoad)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("localPath", localPath);
            return MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).GetAll(runningContext, localPath, searchDepth, excludeSelf, ref pagingInfo, lazyLoad);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="localPath"></param>
        /// <returns></returns>
        public static string GetAllEveryHash(IRunningContext runningContext, string localPath)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(localPath), localPath);

            MetaStorageManager manager = MetaStorageManager.GetManager(runningContext.Kernel);
            StringBuilder builder = new StringBuilder();
            // Implement
            builder.Append(manager.Get(MetaStoreType.Implement).GetNodeHash(runningContext, localPath));
            // Special
            builder.Append(manager.Get(MetaStoreType.Special).GetNodeHash(runningContext, localPath));
            // Basic
            builder.Append(manager.Get(MetaStoreType.Basic).GetNodeHash(runningContext, localPath));
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public static ICollection<T> GetAllEvery<T>(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf)
            where T : IPrimaryMetaModel
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaPath), metaPath);

            Kernel kernel = runningContext.Kernel;
            ICollection<MetaItem> metaItems = InnerGetAllEvery(runningContext, metaPath, searchDepth, excludeSelf, false);
            List<T> results = new List<T>(metaItems.Count);
            foreach(MetaItem metaItem in metaItems)
            {
                if (metaItem.Lcid != 0)
                {
                    // 资源项（多语言显示名）不是主元模型数据，跳过反序列化
                    continue;
                }

                try
                {
                    results.Add(metaItem.Deserialize<T>(kernel));
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        Logger.Error(String.Format("MetaItem {0} fail to create {1}.", metaItem.Path, typeof(T).FullName), ex);
                        continue;
                    }
                    else
                    {
                        throw new MetaException($"MetaItem \"{metaItem.Path}\" deserialize error.", ex);
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public static ICollection<MetaItem> GetAllEvery(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, bool lazyLoad)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaPath), metaPath);
            return InnerGetAllEvery(runningContext, metaPath, searchDepth, excludeSelf, lazyLoad);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        private static ICollection<MetaItem> InnerGetAllEvery(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, bool lazyLoad)
        {
            // 设计态修改元数据期间持有写锁，这里读元数据需要等待写锁释放
            using (MetaDataLock.Get(runningContext.Kernel).Read())
            {
                MetaStorageManager manager = MetaStorageManager.GetManager(runningContext.Kernel);

                // Implement
                ICollection<MetaItem> implements = manager.Get(MetaStoreType.Implement).GetAll(runningContext, metaPath, searchDepth, excludeSelf, null, lazyLoad);
                // Special
                ICollection<MetaItem> specials = manager.Get(MetaStoreType.Special).GetAll(runningContext, metaPath, searchDepth, excludeSelf, null, lazyLoad);
                // Basic
                ICollection<MetaItem> basics = manager.Get(MetaStoreType.Basic).GetAll(runningContext, metaPath, searchDepth, excludeSelf, null, lazyLoad);

                ICollection<MetaItem> results = MergeEvery(MergeEvery(implements, specials), basics);

                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat(@"Get meta every({0}): {1}. Implement = {2}, Special = {3}, Basic = {4}", results.Count, InternalBuildSearchRuleText(metaPath, searchDepth, excludeSelf, 0),
                                     implements.Count,
                                     specials.Count,
                                     basics.Count);
                }

                return results;
            }
        }

        #region 按获取元数据资源的多级元数据资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public static ICollection<MetaItem> GetResourcesEvery(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, int lcid)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaPath), metaPath);

            MetaStorageManager manager = MetaStorageManager.GetManager(runningContext.Kernel);

            // 实施级
            List<MetaItem> implements = manager.Get(MetaStoreType.Implement).GetResources(runningContext, metaPath, excludeSelf, searchDepth, lcid);
            // 行业级
            List<MetaItem> specials = manager.Get(MetaStoreType.Special).GetResources(runningContext, metaPath, excludeSelf, searchDepth, lcid);
            // 基础级
            List<MetaItem> basics = manager.Get(MetaStoreType.Basic).GetResources(runningContext, metaPath, excludeSelf, searchDepth, lcid);

            ICollection<MetaItem> results = MergeEvery(MergeEvery(implements, specials), basics);

            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat(@"Get meta resources every({0}) by ""{1}"": Implement({2}), Special({3}), Basic({4})", results.Count, InternalBuildSearchRuleText(metaPath, searchDepth, excludeSelf, 0),
                                 implements.Count,
                                 specials.Count,
                                 basics.Count);
            }

            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        public static List<string> GetNextLevels(IRunningContext runningContext, MetaStoreType storeType, string current)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            List<string> results = MetaStorageManager.GetManager(runningContext.Kernel).Get(storeType).GetNextLevels(runningContext, current);
            results.Sort();
            return results;
        }

        #region 内部工具方法 - 合并多级元数据

        /// <summary>
        /// 合并多级元数据
        /// </summary>
        /// <param name="list1"></param>
        /// <param name="list2"></param>
        /// <returns></returns>
        private static ICollection<MetaItem> MergeEvery(ICollection<MetaItem> list1, ICollection<MetaItem> list2)
        {
            int list1Count = list1.Count;
            int list2Count = list2.Count;

            if (list1Count == 0)
            {
                return list2;
            }
            if (list2Count == 0)
            {
                return list1;
            }

            List<MetaItem> results = new List<MetaItem>(Math.Max(list1Count, list2Count));

            IEnumerator<MetaItem> enumerator1 = list1.GetEnumerator();
            enumerator1.MoveNext();
            MetaItem item1 = enumerator1.Current;

            IEnumerator<MetaItem> enumerator2 = list2.GetEnumerator();
            enumerator2.MoveNext();
            MetaItem item2 = enumerator2.Current;

            while (item1 != null && item2 != null)
            {
                switch (String.CompareOrdinal(item1.Path, item2.Path))
                {
                    case -1:
                        results.Add(item1);
                        enumerator1.MoveNext();
                        item1 = enumerator1.Current;
                        break;

                    case 0:
                        item1.AddSource(item2.Source);
                        enumerator1.MoveNext();
                        item1 = enumerator1.Current;
                        enumerator2.MoveNext();
                        item2 = enumerator2.Current;
                        break;

                    case 1:
                        results.Add(item2);
                        enumerator2.MoveNext();
                        item2 = enumerator2.Current;
                        break;
                }
            }

            if (item1 != null)
            {
                do
                {
                    results.Add(enumerator1.Current);
                } while (enumerator1.MoveNext());
            }
            else if (item2 != null)
            {
                do
                {
                    results.Add(enumerator2.Current);
                } while (enumerator2.MoveNext());
            }

            return results;
        }

        #endregion

        /// <summary>
        /// 进入元数据暂存作用域（作用域内通过 <see cref="CreateSetCommand(IRunningContext, MetaItem)"/> 等入口写入的元数据进入暂存区）
        /// </summary>
        /// <param name="runningContext">运行上下文</param>
        /// <param name="transactionId">变更事务标识</param>
        /// <param name="deferRestart">是否延迟到作用域结束时统一重启相关服务</param>
        /// <returns>作用域</returns>
        public static IDisposable EnterStaging(IRunningContext runningContext, Comb transactionId, bool deferRestart = true)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            Ea.RunningContext context = Ea.RunningContext.UnwrapRunningContext(runningContext);
            if (context == null)
            {
                throw new ArgumentException("运行上下文不支持暂存作用域。", nameof(runningContext));
            }
            return context.EnterStaging(transactionId, deferRestart);
        }

        #region 创建元数据持久化命令

        /// <summary>
        /// 创建元数据新增或保存命令
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static ICommand CreateSetCommand(IRunningContext runningContext, MetaItem metaItem)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("metaItem", metaItem);
            IMetaStorage storage = MetaStorageManager.GetManager(runningContext.Kernel).Get(metaItem.StoreType);
            Comb stagingTransactionId = runningContext.StagingTransactionId;
            if (!stagingTransactionId.IsEmpty)
            {
                // 暂存作用域内：写入暂存区，不改变正式版本
                Ea.RunningContext stagingContext = Ea.RunningContext.UnwrapRunningContext(runningContext);
                if (stagingContext != null)
                {
                    stagingContext.AddStagingServiceTypeByPath(metaItem.Path);
                }
                return storage.CreateSetTransactionCommand(metaItem, stagingTransactionId);
            }
            return storage.CreateSetCommand(metaItem);
        }

        /// <summary>
        /// 创建元数据删除命令
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public static ICommand CreateDeleteCommand(IRunningContext runningContext, MetaItem metaItem)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("metaItem", metaItem);
            IMetaStorage storage = MetaStorageManager.GetManager(runningContext.Kernel).Get(metaItem.StoreType);
            Comb stagingTransactionId = runningContext.StagingTransactionId;
            if (!stagingTransactionId.IsEmpty)
            {
                // 暂存作用域内：保存为暂存的删除操作，不改变正式版本
                Ea.RunningContext stagingContext = Ea.RunningContext.UnwrapRunningContext(runningContext);
                if (stagingContext != null)
                {
                    stagingContext.AddStagingServiceTypeByPath(metaItem.Path);
                }
                return storage.CreateDeleteTransactionCommand(metaItem, stagingTransactionId);
            }
            return storage.CreateDeleteCommand(metaItem);
        }

        #endregion

        #region 创建搜索规则文本

        /// <summary>
        /// 创建搜索规则文本
        /// </summary>
        /// <param name="primaryMetaModelProvider"></param>
        /// <returns></returns>
        internal static string InternalBuildSearchRuleText(IPrimaryMetaModelProvider primaryMetaModelProvider)
        {
            return InternalBuildSearchRuleText(primaryMetaModelProvider.RootPath, primaryMetaModelProvider.MetaSearchDepth, primaryMetaModelProvider.ExcludeSelf, primaryMetaModelProvider.PathSegmentCount);
        }

        /// <summary>
        /// 创建搜索规则文本
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="searchDepth"></param>
        /// <param name="pathSegmentCount"></param>
        /// <returns></returns>
        internal static string InternalBuildSearchRuleText(string localPath, MetaSearchDepth searchDepth, bool excludeSelf, int pathSegmentCount)
        {
            switch (searchDepth)
            {
                case MetaSearchDepth.Self:
                    return localPath;

                case MetaSearchDepth.Children:
                    return localPath + (excludeSelf ? "+" : String.Empty) + PATH_SEPARATOR;

                default:
                    return localPath + (excludeSelf ? "+" : String.Empty) + PATH_SEPARATOR + PATH_SEPARATOR
                             + (pathSegmentCount > 0 ? string.Format("{{{0}}}", pathSegmentCount) : String.Empty);
            }
        }

        #endregion

        #region 路径处理

        /// <summary>
        /// 设计中标志，置于路径开始，用于表示该元模型正处于设计中
        /// </summary>
        public const string PATH_DESIGNING_SYMBOL = "!";

        /// <summary>
        /// 最近删除的元数据项路径（元数据存储的内部标记项）。
        /// 每次删除元数据时把被删除项的路径写入该项，使该项的版本跟上删除动作，
        /// 保证存储的最高版本（GetMaxVersion）不会因删除而回退或不变。
        /// 该项作为普通元数据项随应用包一起导出/导入，因此导入后目标站点的最高版本与包版本一致；
        /// 它也会出现在设计器的元数据项列表中，并使导出包记录的元数据数量（Count）加一。
        /// </summary>
        public const string LATEST_DELETED_META_PATH = "__LATEST_DELETED__";

        /// <summary>
        /// 
        /// </summary>
        public const string PATH_SEPARATOR = @"\";

        /// <summary>
        /// 
        /// </summary>
        public const char PATH_SEPARATOR_CHAR = '\\';

        /// <summary>
        /// 
        /// </summary>
        public const string DISPLAY_NAME_SEPARATOR = @"/";

        /// <summary>
        /// 
        /// </summary>
        public const char DISPLAY_NAME_SEPARATOR_CHAR = '/';

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool IsMetaPath(string path)
        {
            return !String.IsNullOrEmpty(path) && MetaPathRegex.IsMatch(path);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="path"></param>
        public static void CheckMetaPath(string argName, string path)
        {
            ArgumentValidation.CheckEmpty(argName, path);
            if (!MetaPathRegex.IsMatch(path))
            {
                throw new MetaPathException(Formatter.String(Resources.Ex_Ea_MetaUtil_InvalidMetaPath, argName, path));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        public static bool IsMetaPathSegment(string segment)
        {
            return !String.IsNullOrEmpty(segment) && MetaPathSegmentRegex.IsMatch(segment);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="segment"></param>
        public static void CheckMetaPathSegment(string argName, string segment)
        {
            ArgumentValidation.CheckEmpty(argName, segment);
            if (!MetaPathSegmentRegex.IsMatch(segment))
            {
                throw new MetaPathException(Formatter.String(Resources.Ex_Ea_MetaUtil_InvalidMetaPathSegment, argName, segment));
            }
        }

        /// <summary>
        /// 获取上级路径
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetParent(string path)
        {
            if (String.IsNullOrEmpty(path))
            {
                return path;
            }

            string[] names = Split(path);
            if (names.Length <= 1)
            {
                return String.Empty;
            }

            return String.Join(PATH_SEPARATOR, names, 0, names.Length - 1);
        }

        /// <summary>
        /// 连接片段
        /// </summary>
        /// <param name="path1"></param>
        /// <param name="path2"></param>
        /// <returns></returns>
        public static string Combine(string path1, string path2)
        {
            CheckMetaPath(nameof(path1), path1);
            CheckMetaPath(nameof(path2), path2);
            return String.Concat(path1, PATH_SEPARATOR, path2);
        }

        /// <summary>
        /// 连接片段
        /// </summary>
        /// <param name="path1"></param>
        /// <param name="path2"></param>
        /// <returns></returns>
        public static string Combine(string path1, Comb path2)
        {
            CheckMetaPath(nameof(path1), path1);
            ArgumentValidation.CheckEmpty(nameof(path2), path2);
            return String.Concat(path1, PATH_SEPARATOR, Plain.Serialize(path2));
        }

        /// <summary>
        /// 连接片段
        /// </summary>
        /// <param name="path1"></param>
        /// <param name="path2"></param>
        /// <param name="path3"></param>
        /// <returns></returns>
        public static string Combine(string path1, string path2, string path3)
        {
            CheckMetaPath(nameof(path1), path1);
            CheckMetaPath(nameof(path2), path2);
            CheckMetaPath(nameof(path3), path3);
            return String.Concat(path1, PATH_SEPARATOR, path2, PATH_SEPARATOR, path3);
        }

        /// <summary>
        /// 连接片段
        /// </summary>
        /// <param name="path1"></param>
        /// <param name="path2"></param>
        /// <param name="path3"></param>
        /// <param name="path4"></param>
        /// <returns></returns>
        public static string Combine(string path1, string path2, string path3, string path4)
        {
            CheckMetaPath(nameof(path1), path1);
            CheckMetaPath(nameof(path2), path2);
            CheckMetaPath(nameof(path3), path3);
            CheckMetaPath(nameof(path4), path4);
            return String.Concat(path1, PATH_SEPARATOR, path2, PATH_SEPARATOR, path3, PATH_SEPARATOR, path4);
        }

        /// <summary>
        /// 切分路径为路径片段集合
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string[] Split(string path)
        {
            CheckMetaPath(nameof(path), path);
            return path.Split(PATH_SEPARATOR_CHAR);
        }

        /// <summary>
        /// 切分路径为路径片段集合，并返回指定数量的末尾片段集合
        /// </summary>
        /// <param name="path"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static string[] LastSplit(string path, int count)
        {
            CheckMetaPath(nameof(path), path);
            string[] segments = path.Split(PATH_SEPARATOR_CHAR);
            if (segments.Length < count)
            {
                throw new ArgumentException(nameof(path));
            }
            string[] results = new string[count];
            Array.Copy(segments, segments.Length - count, results, 0, count);
            return results;
        }

        /// <summary>
        /// 返回最后一个片段
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string LastSegment(string path)
        {
            CheckMetaPath(nameof(path), path);
            int index = path.LastIndexOf(PATH_SEPARATOR_CHAR);
            return index < 0 ? path : path.Substring(index + 1);
        }

        /// <summary>
        /// 连接显示名（用分隔符隔开）
        /// </summary>
        /// <param name="displayNames"></param>
        /// <returns></returns>
        public static string CombineDisplayNames(params object[] displayNames)
        {
            return CUtil.Join<object>(displayNames, DISPLAY_NAME_SEPARATOR);
        }

        #endregion

        #region 版本

        /// <summary>
        /// 获取友好的版本号（带日期时间，方便理解）
        /// </summary>
        /// <param name="version"></param>
        /// <param name="ignoreZero"></param>
        /// <returns></returns>
        public static string BuildFriendlyVersion(long version)
        {
            if (version == 0L)
            {
                return version.ToString();
            }

            DateTime dateTime = new DateTime(version);
            dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
            return String.Concat(dateTime.ToString("yyyy.MMdd.HHmmss"), ".", (version - dateTime.Ticks));
        }

        /// <summary>
        /// 获取友好的联合版本号
        /// </summary>
        /// <param name="basicVersion"></param>
        /// <param name="speicalVersion"></param>
        /// <param name="implementVersion"></param>
        /// <param name="ignoreZero"></param>
        /// <returns></returns>
        public static string BuildFriendlyVersion(long basicVersion, long speicalVersion, long implementVersion)
        {
            string[] versions = new string[3];
            versions[0] = BuildFriendlyVersion(basicVersion);
            versions[1] = BuildFriendlyVersion(speicalVersion);
            versions[2] = BuildFriendlyVersion(implementVersion);
            return string.Join("_", versions);
        }

        #endregion

        #region 元模型工具方法

        #region 二级元模型搜索路径组装方法

        /// <summary>
        /// 
        /// </summary>
        public const char PATH_PROPERTY_INDEX_QUOTE_CHAR = '"';

        /// <summary>
        /// 
        /// </summary>
        public const string PATH_PROPERTY_INDEX_QUOTE = "[";

        /// <summary>
        /// 
        /// </summary>
        public const string PATH_PROPERTY_INDEX_QUOTE_BEGIN = "[";

        /// <summary>
        /// 
        /// </summary>
        public const string PATH_PROPERTY_INDEX_QUOTE_END = "]";

        /// <summary>
        /// 
        /// </summary>
        public const string PATH_PROPERTY_INDEX_QUOTE_QUOTE = "\"\"";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool IsSecondaryMetaModelPath(string path)
        {
            return !String.IsNullOrEmpty(path) && SecondaryMetaModelPathRegex.IsMatch(path);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static void CheckSecondaryMetaModelPath(string argName, string path)
        {
            ArgumentValidation.CheckEmpty(argName, path);
            if (!SecondaryMetaModelPathRegex.IsMatch(path))
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_InvalidSecondaryMetaModelPath, argName, path));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argName"></param>
        /// <param name="propertyIndex"></param>
        /// <returns></returns>
        public static void CheckSecondaryMetaModelPropertyIndex(string argName, string propertyIndex)
        {
            ArgumentValidation.CheckEmpty(argName, propertyIndex);
            if (!SecondaryMetaModelPathPropertyIndexRegex.IsMatch(propertyIndex))
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_InvalidSecondaryMetaModelPathPropertyIndex, argName, propertyIndex));
            }
        }

        /// <summary>
        /// 组装二级元模型搜索路径
        /// </summary>
        /// <param name="previous"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public static string CombineSeconaryPath(string previous, string property)
        {
            CheckSecondaryMetaModelPath("previous", previous);
            ArgumentValidation.CheckVariableName("property", property);
            return string.IsNullOrEmpty(previous) ? property : String.Concat(previous, PATH_SEPARATOR, property);
        }

        /// <summary>
        /// 组装二级元模型搜索路径
        /// </summary>
        /// <param name="previous"></param>
        /// <param name="indexProperty"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static string CombineSeconaryPath(string previous, string indexProperty, string index)
        {
            CheckSecondaryMetaModelPath("previous", previous);
            ArgumentValidation.CheckVariableName("indexProperty", indexProperty);
            CheckSecondaryMetaModelPropertyIndex("index", index);

            if (index.IndexOf(PATH_SEPARATOR_CHAR) >= 0)
            {
                return string.Concat(PATH_PROPERTY_INDEX_QUOTE, index.IndexOf(PATH_PROPERTY_INDEX_QUOTE_CHAR) >= 0
                                                                                    ? index.Replace(PATH_PROPERTY_INDEX_QUOTE, PATH_PROPERTY_INDEX_QUOTE_QUOTE)
                                                                                    : index, PATH_PROPERTY_INDEX_QUOTE);
            }

            return index.IndexOf(PATH_PROPERTY_INDEX_QUOTE_CHAR) >= 0
                         ? string.Concat(PATH_PROPERTY_INDEX_QUOTE, index.Replace(PATH_PROPERTY_INDEX_QUOTE, PATH_PROPERTY_INDEX_QUOTE_QUOTE), PATH_PROPERTY_INDEX_QUOTE)
                         : index;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public static IPrimaryMetaModel NullSafeGetPrimary(IMetaModel metaModel)
        {
            return RecursiveNullSafeGetPrimary(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        private static IPrimaryMetaModel RecursiveNullSafeGetPrimary(IMetaModel metaModel)
        {
            if (metaModel == null)
            {
                return null;
            }
            IPrimaryMetaModel primary = metaModel as IPrimaryMetaModel;
            return primary ?? RecursiveNullSafeGetPrimary(((ISecondaryMetaModel) metaModel).ParentModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public static IPrimaryMetaModel GetPrimary(IMetaModel metaModel)
        {
            ArgumentValidation.CheckNull(nameof(metaModel), metaModel);
            return RecursiveGetPrimary(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        private static IPrimaryMetaModel RecursiveGetPrimary(IMetaModel metaModel)
        {
            IPrimaryMetaModel primary = metaModel as IPrimaryMetaModel;
            if (primary != null)
            {
                return primary;
            }

            IMetaModel parent = ((ISecondaryMetaModel) metaModel).ParentModel;
            if (parent == null)
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_CannotFindPrimary, metaModel.GetType()));
            }
            return RecursiveNullSafeGetPrimary(parent);
        }

        /// <summary>
        /// 获取从属元模型的标识（不包含主模型标识）
        /// </summary>
        /// <param name="secondaryMetaModel"></param>
        /// <returns></returns>
        public static string BuildPath(ISecondaryMetaModel secondaryMetaModel)
        {
            Stack<SecondaryMetaModelPathSegment> secondaryPathSegments = new Stack<SecondaryMetaModelPathSegment>();
            IMetaModel metaModel;
            do
            {
                secondaryPathSegments.Push(secondaryMetaModel.PathSegment);
                metaModel = secondaryMetaModel.ParentModel;
#if DEBUG
                Debug.AssertIsNotNull(metaModel);
#endif
                if (metaModel == null)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_ParentMetaModelCannotBeNull, secondaryMetaModel.GetType()));
                }
            } while ((secondaryMetaModel = metaModel as ISecondaryMetaModel) != null);

            bool first = true;
            StringBuilder secondaryBuilder = new StringBuilder();
            foreach (SecondaryMetaModelPathSegment segment in secondaryPathSegments)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    secondaryBuilder.Append(PATH_SEPARATOR_CHAR);
                }
                secondaryBuilder.Append(segment);
            }
            return secondaryBuilder.ToString();
        }

        /// <summary>
        /// 获取指定模型的元模型标识，包括设计中的标记
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public static MetaModelKey BuildKey(IMetaModel metaModel)
        {
            ArgumentValidation.CheckNull(nameof(metaModel), metaModel);

            IPrimaryMetaModel primary = metaModel as IPrimaryMetaModel;
            if (primary != null)
            {
                return new MetaModelKey(primary.MetaPath, null, primary.IsDesigning);
            }

            IMetaModel traceMetaModel = metaModel;
            Stack<SecondaryMetaModelPathSegment> secondaryPathSegments = new Stack<SecondaryMetaModelPathSegment>();
            ISecondaryMetaModel secondaryMetaModel = (ISecondaryMetaModel) traceMetaModel;
            do
            {
                secondaryPathSegments.Push(secondaryMetaModel.PathSegment);
                traceMetaModel = secondaryMetaModel.ParentModel;
#if DEBUG
                Debug.AssertIsNotNull(traceMetaModel);
#endif
                if (traceMetaModel == null)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_ParentMetaModelCannotBeNull, secondaryMetaModel.GetType()));
                }
            } while ((secondaryMetaModel = traceMetaModel as ISecondaryMetaModel) != null);

            bool first = true;
            StringBuilder secondaryBuilder = new StringBuilder();
            foreach (SecondaryMetaModelPathSegment segment in secondaryPathSegments)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    secondaryBuilder.Append(PATH_SEPARATOR_CHAR);
                }
                secondaryBuilder.Append(segment);
            }

            IPrimaryMetaModel primaryMetaModel = (IPrimaryMetaModel) traceMetaModel;
            return new MetaModelKey(primaryMetaModel.MetaPath, secondaryBuilder.ToString(), primaryMetaModel.IsDesigning);
        }

        /// <summary>
        /// 指定模型是否有同样的元模型标识（忽略是否设计中标记）
        /// </summary>
        /// <param name="metaModel1"></param>
        /// <param name="metaModel2"></param>
        /// <returns></returns>
        public static bool IsSameKey(IMetaModel metaModel1, IMetaModel metaModel2)
        {
            if(metaModel1 == null)
            {
                return metaModel2 == null;
            }
            else if (metaModel2 == null)
            {
                return false;
            }

            if (metaModel1.GetType() != metaModel2.GetType())
            {
                // 类型不匹配，元模型标识必然不相等
                return false;
            }

            MetaModelKey key1 = BuildKey(metaModel1), key2 = BuildKey(metaModel2);
            return key1.Primary == key2.Primary && key1.Secondary == key2.Secondary;
        }

        #endregion

        #region 获取元模型的友好名称（可用于注释，如更新说明）

        /// <summary>
        /// 获取元模型的友好名称（可用于注释，如更新说明）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public static string GetFriendlyName(IRunningContext runningContext, IMetaModel metaModel)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaModel), metaModel);

            IPrimaryMetaModel primary = metaModel as IPrimaryMetaModel;
            if (primary != null)
            {
                return GetFriendlyName(runningContext, primary);
            }

            ResourceManager rm = runningContext.Kernel.Resource;
            IMetaModel traceMetaModel = metaModel;
            Stack<SecondaryMetaModelPathSegment> secondaryPathSegments = new Stack<SecondaryMetaModelPathSegment>();
            Stack<string> secondaryFriendlyNames = new Stack<string>();
            ISecondaryMetaModel secondaryMetaModel = (ISecondaryMetaModel)traceMetaModel;
            do
            {
                string friendlyName = null;
                if (secondaryMetaModel is IDesigningDisplayName ddn)
                {
                    friendlyName = ddn.GetDesigningDisplayName(runningContext);
                }
                if (string.IsNullOrEmpty(friendlyName) && secondaryMetaModel is IMetaModelDisplayName mmdn)
                {
                    friendlyName = mmdn.DisplayName.Get(runningContext);
                }
                if (string.IsNullOrEmpty(friendlyName))
                {
                    friendlyName = secondaryMetaModel.ModelComment;
                }

                secondaryPathSegments.Push(secondaryMetaModel.PathSegment);
                traceMetaModel = secondaryMetaModel.ParentModel;
                if (traceMetaModel == null)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_ParentMetaModelCannotBeNull, secondaryMetaModel.GetType()));
                }

                if (string.IsNullOrEmpty(friendlyName))
                {
                    friendlyName = rm.GetPropertyString(traceMetaModel.GetType(), secondaryMetaModel.PathSegment.Property) ?? secondaryMetaModel.PathSegment.Property;
                }
                secondaryFriendlyNames.Push(friendlyName);
            } while ((secondaryMetaModel = traceMetaModel as ISecondaryMetaModel) != null);

            primary = (IPrimaryMetaModel)traceMetaModel;

            string primaryFriendlyName = GetFriendlyName(runningContext, primary);
            string secondaryFriendlyName = CUtil.Join(secondaryFriendlyNames, ".");
            return $"{primaryFriendlyName}//{secondaryFriendlyName}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <returns></returns>
        private static string GetFriendlyName(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel)
        {
            string displayName = null;
            if (string.IsNullOrEmpty(displayName) && primaryMetaModel is IDesigningDisplayName ddn)
            {
                displayName = ddn.GetDesigningDisplayName(runningContext);
            }
            if (string.IsNullOrEmpty(displayName) && primaryMetaModel is IMetaModelDisplayName metaModelDisplayName)
            {
                displayName = metaModelDisplayName.DisplayName.Get(runningContext);
            }
            if (string.IsNullOrEmpty(displayName))
            {
                displayName = primaryMetaModel.ModelComment;
            }
            if (string.IsNullOrEmpty(displayName))
            {
                displayName = Split(primaryMetaModel.MetaPath).Last<string>();
            }

            string typeFriendlyName = runningContext.GetString(primaryMetaModel.GetType());
            return $"{displayName}({typeFriendlyName})";
        }

        #endregion

        #region 元模型

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static MetaModelManager GetModelManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return MetaModelManager.GetInstance(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static IMetaModel EnsureGet(IRunningContext runningContext, MetaModelKey key)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(key), key);
            return MetaModelManager.GetInstance(runningContext.Kernel).EnsureGet(runningContext, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T EnsureGet<T>(IRunningContext runningContext, MetaModelKey key) where T : IMetaModel
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(key), key);
            return (T) MetaModelManager.GetInstance(runningContext.Kernel).EnsureGet(runningContext, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static T GetSingleton<T>(IRunningContext runningContext) where T : class, ISingletonMetaModel, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            IPrimaryMetaModelProvider provider = MetaModelManager.GetInstance(runningContext.Kernel).GetProvider(typeof (T));
            return ((ISingletonMetaModelService<T>) runningContext.Kernel.Services.EnsureGet(runningContext, provider.ServiceType)).Model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static ISingletonMetaModel GetSingleton(IRunningContext runningContext, Type type)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            IPrimaryMetaModelProvider provider = MetaModelManager.GetInstance(runningContext.Kernel).GetProvider(type);
            return ((ISingletonMetaModelService)runningContext.Kernel.Services.EnsureGet(runningContext, provider.ServiceType)).SingletonMetaModel;
        }

        /// <summary>
        /// 克隆元模型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public static T Clone<T>(IRunningContext runningContext, T model) where T : IMetaModel
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (Equals(model, null))
            {
                return default(T);
            }

            IPrimaryMetaModel primary = GetPrimary(model);
            IPrimaryMetaModelProvider provider = MetaModelManager.GetInstance(runningContext.Kernel).GetProvider(primary.GetType());
            IPrimaryMetaModel primaryClone = provider.Clone(runningContext, primary);
            if (model is IPrimaryMetaModel)
            {
                return (T) primaryClone;
            }

            MetaModelKey metaModelKey = BuildKey(model);
            ISecondaryMetaModel secondaryClone;
            if (MetaModelManager.TryGetSecondaryMetaModel(runningContext, primaryClone, metaModelKey.Secondary, out secondaryClone))
            {
                return (T) secondaryClone;
            }
            throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaUtil_CloneModelError, model.GetType(), metaModelKey));
        }

        #endregion

        #region 事务备注

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public static string CommentNew(IRunningContext runningContext, IMetaModel model)
        {
            if (model is PrimaryMetaModel)
            {
                return $"新增“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”";
            }
            else
            {
                return $"新增“{runningContext.GetString(model.GetType())}”到“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <param name="appendix"></param>
        /// <returns></returns>
        public static string CommentNew(IRunningContext runningContext, IMetaModel model, string appendix)
        {
            if (string.IsNullOrEmpty(appendix))
            {
                return CommentNew(runningContext, model);
            }
            else
            {
                return $"{CommentNew(runningContext, model)}，{appendix}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <param name="appendix"></param>
        /// <returns></returns>
        public static string CommentModify(IRunningContext runningContext, IMetaModel model, string appendix = null)
        {
            if (string.IsNullOrEmpty(appendix))
            {
                return $"修改“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”";
            }
            else
            {
                return $"修改“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”,{appendix}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public static string CommentDelete(IRunningContext runningContext, IMetaModel model)
        {
            return $"删除“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static string CommentAny(IRunningContext runningContext, IMetaModel model, string action)
        {
            return $"{action}“{MetaUtil.GetFriendlyName(runningContext, model.PrimaryModel)}”";
        }

        #endregion

        #region 元模型持久化命令

        /// <summary>
        /// 创建元模型的设置（新增或修改）命令
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static ICommand CreateSetCommand(IMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(model), model);
            return new MetaModelSetCommand(model);
        }

        /// <summary>
        /// 创建元模型的删除命令
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static ICommand CreateDeleteCommand(IMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(model), model);
            return new MetaModelDeleteCommand(BuildKey(model));
        }

        /// <summary>
        /// 创建元模型的删除命令
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static ICommand CreateDeleteCommand(MetaModelKey key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return new MetaModelDeleteCommand(key);
        }

        #endregion

        /// <summary>
        /// 格式化版本为带日期时间的友好格式
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string FormatVersion(long version)
        {
            DateTime dateTime = new DateTime(version);
            dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
            return String.Concat(dateTime.ToString("yyyy.MMdd.HHmmss"), ".", (version - dateTime.Ticks));
        }
    }
}
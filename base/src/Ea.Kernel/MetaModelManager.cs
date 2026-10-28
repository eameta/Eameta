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
using System.ComponentModel.Design;
using Ea.Data;
using Ea.Meta;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 元模型管理器
    /// </summary>
    public sealed class MetaModelManager
    {
        private readonly MultiKeyDictionary<string, Dictionary<int, IPrimaryMetaModelProvider>> indexing = new MultiKeyDictionary<string, Dictionary<int, IPrimaryMetaModelProvider>>();
        private readonly Dictionary<Type, IPrimaryMetaModelProvider> rootTypeDictionary = new Dictionary<Type, IPrimaryMetaModelProvider>();
        private readonly Dictionary<Type, IPrimaryMetaModelProvider> typeDictionary = new Dictionary<Type, IPrimaryMetaModelProvider>();

        /// <summary>
        /// 元模型提供器管理器
        /// </summary>
        /// <param name="kernel"></param>
        private MetaModelManager(Kernel kernel)
        {
            foreach(IPrimaryMetaModelProvider provider in kernel.Extension.CreateInstances<IPrimaryMetaModelProvider>())
            {
                AddToIndex(indexing, provider);
                rootTypeDictionary.Add(provider.RootType, provider);
                typeDictionary.Add(provider.RootType, provider);
            }

            // 查找并注册主模型的所有派生实现类型
            Type primaryMetaModelInterfaceType = typeof (IPrimaryMetaModel);
            foreach(Type modelType in kernel.Extension.SimpleClass(primaryMetaModelInterfaceType).Types)
            {
                Type searchType = modelType;
                do
                {
                    IPrimaryMetaModelProvider provider;
                    if (rootTypeDictionary.TryGetValue(searchType, out provider))
                    {
                        if (searchType != modelType)
                        {
                            typeDictionary.Add(modelType, provider);
                        }
                        
                        AbstractPrimaryMetaModelProvider simpleProvider = provider as AbstractPrimaryMetaModelProvider;
                        if (simpleProvider != null)
                        {
                            simpleProvider.RegisterImplementType(modelType);
                        }
                        break;
                    }

                    searchType = searchType.BaseType;
                } while (searchType != null && primaryMetaModelInterfaceType.IsAssignableFrom(searchType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="indexing"></param>
        /// <param name="provider"></param>
        private static void AddToIndex(MultiKeyDictionary<string, Dictionary<int, IPrimaryMetaModelProvider>> indexing, IPrimaryMetaModelProvider provider)
        {
            indexing.Ensure(delegate
                                     {
                                         return new Dictionary<int, IPrimaryMetaModelProvider>();
                                     },
                                 delegate(Dictionary<int, IPrimaryMetaModelProvider> segmentCountMap)
                                     {
                                         segmentCountMap.Add(provider.PathSegmentCount, provider);
                                     },
                                 MetaUtil.Split(provider.RootPath));
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<IPrimaryMetaModelProvider> Providers
        {
            get { return rootTypeDictionary.Values; }
        }

        #region 获取Provider

        #region 按模型类型获取Provider

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelType"></param>
        /// <returns></returns>
        public IPrimaryMetaModelProvider GetProvider(Type modelType)
        {
            ArgumentValidation.CheckNull(nameof(modelType), modelType);

            Type currentModelType = modelType;
            IPrimaryMetaModelProvider provider;
            do
            {
                if (TryGetProviderImpl(currentModelType, out provider))
                {
                    return provider;
                }

                currentModelType = currentModelType.BaseType;
            } while (!(currentModelType == typeof(object)));

            throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundProviderByType, modelType));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelType"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        private bool TryGetProviderImpl(Type modelType, out IPrimaryMetaModelProvider provider)
        {
            return typeDictionary.TryGetValue(modelType, out provider);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="modelType"></param>
        /// <returns></returns>
        public int GetModelPriority(Kernel kernel, Type modelType)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            IPrimaryMetaModelProvider provider = GetProvider(modelType);
            if (provider.ServiceType == null)
            {
                // 不依赖服务，优先级最高
                return 0;
            }
            return kernel.Services.GetInfo(provider.ServiceType).Priority;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public bool TryGetProvider(string metaPath, out IPrimaryMetaModelProvider provider)
        {
            ArgumentValidation.CheckEmpty(nameof(metaPath), metaPath);
            return InnerTryGetProvider(MetaModelKey.Deserialize(metaPath).Primary, out provider);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        public IPrimaryMetaModelProvider GetProvider(string metaPath)
        {
            ArgumentValidation.CheckNull(nameof(metaPath), metaPath);
            return InternalGetProvider(metaPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        internal IPrimaryMetaModelProvider InternalGetProvider(string metaPath)
        {
#if DEBUG
            Debug.AssertIsNotNull(metaPath);
#endif

            MetaModelKey key = MetaModelKey.Deserialize(metaPath);
            IPrimaryMetaModelProvider provider;
            if (InnerTryGetProvider(key.Primary, out provider))
            {
                return provider;
            }
            throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundProviderByPath, key.Primary));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPathWithoutDesigningSymbol">不带设计标志的路径</param>
        /// <param name="provider"></param>
        /// <returns></returns>
        private bool InnerTryGetProvider(string metaPathWithoutDesigningSymbol, out IPrimaryMetaModelProvider provider)
        {
            string[] methPathSegments = MetaUtil.Split(metaPathWithoutDesigningSymbol);

            Dictionary<int, IPrimaryMetaModelProvider> segmentCountMap;
            if (!indexing.TryGetLast(out segmentCountMap, methPathSegments))
            {
                provider = null;
                return false;
            }

            // 优先按片段数量匹配，其次按默认的零值匹配
            return segmentCountMap.TryGetValue(methPathSegments.Length, out provider) || segmentCountMap.TryGetValue(0, out provider);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        public IPrimaryMetaModel GetPrimary(IRunningContext runningContext, string metaPath)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaPath), metaPath);
            return InnerGetPrimary(runningContext, MetaModelKey.Deserialize(metaPath));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey"></param>
        /// <returns></returns>
        public IMetaModel Get(IRunningContext runningContext, MetaModelKey metaModelKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaModelKey), metaModelKey);

            try
            {
                IPrimaryMetaModel primaryMetaModel = InnerGetPrimary(runningContext, metaModelKey);

                // 只获取主模型的情况
                if (string.IsNullOrEmpty(metaModelKey.Secondary))
                {
                    return primaryMetaModel;
                }

                // 继续获取二级模型
                ISecondaryMetaModel secondaryMetaModel;
                if (TryGetSecondaryMetaModel(runningContext, primaryMetaModel, metaModelKey.Secondary, out secondaryMetaModel))
                {
                    return secondaryMetaModel;
                }
            }
            catch(Exception ex)
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundSecondaryModel, metaModelKey.Primary, metaModelKey.Secondary), ex);
            }

            throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundSecondaryModel, metaModelKey.Primary, metaModelKey.Secondary));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey"></param>
        /// <returns></returns>
        public IMetaModel EnsureGet(IRunningContext runningContext, MetaModelKey metaModelKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaModelKey), metaModelKey);

            IPrimaryMetaModel primaryMetaModel = InnerGetPrimary(runningContext, metaModelKey);

            // 只获取主模型的情况
            if (string.IsNullOrEmpty(metaModelKey.Secondary))
            {
                return primaryMetaModel;
            }

            return EnsureGetSecondaryMetaModel(runningContext, primaryMetaModel, metaModelKey.Secondary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private IPrimaryMetaModel InnerGetPrimary(IRunningContext runningContext, MetaModelKey key)
        {
            IPrimaryMetaModelProvider provider;
            if (!InnerTryGetProvider(key.Primary, out provider))
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundProviderByPath, key.Primary));
            }

            IPrimaryMetaModel primaryMetaModel;

            // 设计状态
            if (runningContext.Kernel.Properties.ConfigurationSection.Designable && key.IsDesigning)
            {
                if (PrimaryMetaModel.TryGetDesigning(runningContext, key.Primary, out primaryMetaModel))
                {
                    return primaryMetaModel;
                }
            }

            if (!provider.TryGet(runningContext, key.Primary, out primaryMetaModel))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundPrimaryModelByProvider, provider.GetType(), key.Primary));
            }

            return primaryMetaModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, MetaModelKey key, out IMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(key), key);

            IPrimaryMetaModelProvider provider;
            if (!InnerTryGetProvider(key.Primary, out provider))
            {
                model = null;
                return false;
            }

            IPrimaryMetaModel primaryMetaModel;
            if (!provider.TryGet(runningContext, key.Primary, out primaryMetaModel))
            {
                model = null;
                return false;
            }
            
            // 只获取主模型的情况
            if (string.IsNullOrEmpty(key.Secondary))
            {
                model = primaryMetaModel;
                return true;
            }

            // 继续获取二级模型
            ISecondaryMetaModel secondaryMetaModel;
            if (TryGetSecondaryMetaModel(runningContext, primaryMetaModel, key.Secondary, out secondaryMetaModel))
            {
                model = secondaryMetaModel;
                return true;
            }

            model = null;
            return false;
        }

        #region 修正

        /// <summary>
        /// 是否有模型需要修正
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool HasIncorrect(IRunningContext runningContext)
        {
            foreach(IPrimaryMetaModelProvider provider in Providers)
            {
                if (provider.HasIncorrect(runningContext))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 修正模型
        /// </summary>
        /// <param name="runningContext"></param>
        public void Correct(IRunningContext runningContext)
        {
            foreach (IPrimaryMetaModelProvider provider in Providers)
            {
                provider.Correct(runningContext);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <param name="secondaryMetaModelPath"></param>
        /// <param name="secondaryMetaModel"></param>
        /// <returns></returns>
        internal static bool TryGetSecondaryMetaModel(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel, string secondaryMetaModelPath, out ISecondaryMetaModel secondaryMetaModel)
        {
            SecondaryMetaModelPathSegmentEnumerator enumerator = new SecondaryMetaModelPathSegmentEnumerator(secondaryMetaModelPath);
            IMetaModel current = primaryMetaModel;
            enumerator.Reset();
            while(enumerator.MoveNext())
            {
                SecondaryMetaModelPathSegment segment = enumerator.Current;
                current = segment.InternalEval(runningContext, current);
                if (current == null)
                {
                    secondaryMetaModel = null;
                    return false;
                }
            }

            secondaryMetaModel = (ISecondaryMetaModel) current;
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <param name="pathSegments"></param>
        /// <param name="secondaryMetaModel"></param>
        /// <returns></returns>
        internal static bool TryGetSecondaryMetaModel(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel, ICollection<SecondaryMetaModelPathSegment> pathSegments, out ISecondaryMetaModel secondaryMetaModel)
        {
            IMetaModel current = primaryMetaModel;
            foreach(SecondaryMetaModelPathSegment segment in pathSegments)
            {
                current = segment.InternalEval(runningContext, current);
                if (current == null)
                {
                    secondaryMetaModel = null;
                    return false;
                }
            }

            secondaryMetaModel = (ISecondaryMetaModel)current;
            return true;
        }

        /// <summary>
        /// 确保二级模型生成
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <param name="secondaryMetaModelPath"></param>
        /// <returns></returns>
        internal static ISecondaryMetaModel EnsureGetSecondaryMetaModel(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel, string secondaryMetaModelPath)
        {
            SecondaryMetaModelPathSegmentEnumerator enumerator = new SecondaryMetaModelPathSegmentEnumerator(secondaryMetaModelPath);
            IMetaModel current = primaryMetaModel;
            enumerator.Reset();
            while (enumerator.MoveNext())
            {
                SecondaryMetaModelPathSegment segment = enumerator.Current;
                current = segment.InternalEval(runningContext, current) ?? segment.Create(runningContext, current);
            }

            return (ISecondaryMetaModel) current;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static MetaModelManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<MetaModelManager>(delegate { return new MetaModelManager(kernel); });
        }
    }
}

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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ICustomService))]
    sealed class CustomService : AbstractService, ICustomService
    {
        private ConcurrentDictionary<string, CacheItem> customCache;

        /// <summary>
        /// 获取指定路径下的客制化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="relativePath"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        public bool TryGet<T>(IRunningContext runningContext, string relativePath, out T custom) where T: Custom
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return TryGetImpl(runningContext, relativePath, out custom);
        }

        /// <summary>
        /// 获取指定路径下的客制化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="relativePath"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        private bool TryGetImpl<T>(IRunningContext runningContext, string relativePath, out T custom) where T : Custom
        {
            CustomProvider provider = ProviderManager.GetProvider(typeof(T));
            string path = CustomUtil.Combine(provider.BasePath, relativePath);

            CacheItem cacheItem = customCache.GetOrAdd(path, delegate (string _path)
            {
                try
                {
                    CustomItem customItem;
                    if (runningContext.Actuator<CustomAccessObject>().TryGet(_path, DataKey.Empty, out customItem))
                    {
                        T _custom = (T)Deserialize(runningContext, customItem, typeof(T));
                        return new CacheItem(_custom);
                    }
                    return new CacheItem(default(T));
                }
                catch(Exception ex)
                {
                    Logger.Error($"获取客制化数据{path}时发生异常。", ex);
                    return new CacheItem(default(T));
                }
            });

            custom = (T)cacheItem.Value;
            return custom != default(T);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        /// <returns></returns>
        public ICommand CreateSetCommand(Custom custom)
        {
            return new CustomSetCommand(custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        /// <returns></returns>
        public ICommand CreateDeleteCommand(Custom custom)
        {
            return new CustomDeleteCommand(custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customType"></param>
        /// <returns></returns>
        internal CustomProviderManager ProviderManager
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        public void RemoveCache(string path)
        {
            customCache.TryRemove(path, out _);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            ProviderManager = new CustomProviderManager(runningContext.Kernel);

            customCache = new ConcurrentDictionary<string, CacheItem>();
            foreach(CustomProvider provider in ProviderManager.Providers)
            {
                LoadAll(runningContext, provider, customCache);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="provider"></param>
        /// <param name="cache"></param>
        private static void LoadAll(IRunningContext runningContext, CustomProvider provider, ConcurrentDictionary<string, CacheItem> cache)
        {
            foreach(CustomItem customItem in runningContext.Actuator<CustomAccessObject>().List(provider.BasePath, provider.ItemRange))
            {
                try
                {
                    Custom custom = Deserialize(runningContext, customItem, provider.Type);
                    cache.TryAdd(customItem.Path, new CacheItem(custom));
                }
                catch(Exception ex)
                {
                    Logger.Warn(string.Format("Custom {0} deserialize error.", customItem.Path), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="customItem"></param>
        /// <param name="type"></param>
        private static Custom Deserialize(IRunningContext runningContext, CustomItem customItem, Type type)
        {
            Kernel kernel = runningContext.Kernel;

            object custom;
            try
            {
                if (typeof(ISerializationCustom).IsAssignableFrom(type))
                {
                    custom = kernel.CreateInstance(type);
                    ((ISerializationCustom)custom).Deserialize(kernel, customItem);
                }
                else
                {
                    custom = XmlUtil.Deserialize(kernel, customItem.Content);
                }
            }
            catch (Exception ex)
            {
                throw new CustomException($"反序列化{type.FullName}时发生异常(Path={customItem.Path})。", ex);
            }

            ((Custom)custom).Initialize(runningContext);
            return (Custom)custom;
        }

        #region 缓存项

        /// <summary>
        /// 
        /// </summary>
        private sealed class CacheItem
        {
            private readonly Custom value;

            public CacheItem(Custom value)
            {
                this.value = value;
            }

            /// <summary>
            /// 
            /// </summary>
            public Custom Value
            {
                get { return value; }
            }
        }

        #endregion
    }
}

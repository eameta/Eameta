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
using System.Globalization;
using Ea.Concurrent;
using Ea.Meta;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceCultureManager
    {
        private readonly CultureInfo culture;
        private readonly int lcid;
        private readonly ConcurrentDictionary<Type, ProviderResources> providers;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        internal MetaResourceCultureManager(CultureInfo culture)
        {
            this.culture = culture;
            lcid = culture.LCID;
            providers = new ConcurrentDictionary<Type, ProviderResources>();
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo Culture
        {
            get { return culture; }
        }

        /// <summary>
        /// 清空当前文化的资源缓存，使后续读取重新从元数据加载。
        /// </summary>
        public void Clear()
        {
            providers.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <returns></returns>
        public MetaResource Ensure(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(primaryMetaModel), primaryMetaModel);

            IPrimaryMetaModelProvider provider = MetaUtil.GetModelManager(runningContext.Kernel).GetProvider(primaryMetaModel.GetType());
            ProviderResources prs = providers.GetOrAdd(provider.RootType,
                                                                  delegate
                                                                      {
                                                                          //
                                                                          return new ProviderResources(runningContext, provider, lcid);
                                                                      });
            return prs.Ensure(runningContext, primaryMetaModel.MetaPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="primaryMetaModel"></param>
        /// <param name="metaResource"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, IPrimaryMetaModel primaryMetaModel, out MetaResource metaResource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(primaryMetaModel), primaryMetaModel);


            IPrimaryMetaModelProvider provider = MetaUtil.GetModelManager(runningContext.Kernel).GetProvider(primaryMetaModel.GetType());
            ProviderResources prs = providers.GetOrAdd(provider.RootType,
                                                                  delegate
                                                                  {
                                                                      //
                                                                      return new ProviderResources(runningContext, provider, lcid);
                                                                  });
            return prs.TryGet(primaryMetaModel.MetaPath, out metaResource);
        }

        #region 内嵌类 - 提供器资源

        /// <summary>
        /// 
        /// </summary>
        private sealed class ProviderResources
        {
            private readonly ConcurrentDictionary<string, MetaResource> dictionary = new ConcurrentDictionary<string, MetaResource>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="provider"></param>
            /// <param name="lcid"></param>
            public ProviderResources(IRunningContext runningContext, IPrimaryMetaModelProvider provider, int lcid)
            {
                foreach (MetaItem metaItem in MetaUtil.GetResourcesEvery(runningContext, provider.RootPath, provider.MetaSearchDepth, provider.ExcludeSelf, lcid))
                {
                    MetaResource metaResource = new MetaResource(metaItem.StoreType, metaItem.Path);
                    metaResource.LoadXml(metaItem.Content);
                    dictionary[metaItem.Path] = metaResource;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="path"></param>
            /// <param name="metaResource"></param>
            /// <returns></returns>
            public bool TryGet(string path, out MetaResource metaResource)
            {
                return dictionary.TryGetValue(path, out metaResource);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="path"></param>
            /// <returns></returns>
            public MetaResource Ensure(IRunningContext runningContext, string path)
            {
                MetaStoreType storeType = runningContext.Kernel.DesignStoreType;
                if (storeType == MetaStoreType.None)
                {
                    // 设计不可用时仍按基础级读取既有资源，避免运行时资源读取失败
                    storeType = MetaStoreType.Basic;
                }
                return dictionary.GetOrAdd(path, delegate { return new MetaResource(storeType, path); });
            }
        }

        #endregion
    }
}
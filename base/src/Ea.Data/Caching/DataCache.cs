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

using Ea.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataCache
    {
        private readonly TokenCacheVisitor token;
        private readonly Token2CacheVisitor token2;
        private readonly EdataCacheVisitor edata;
        private readonly CriteriaCacheVisitor criteria;
        private readonly CriteriaCacheScalarsVisitor criteriaScalars;
        private readonly CriteriaCacheScalarVisitor criteriaScalar;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="cache"></param>
        internal DataCache(IRunningContext runningContext, ITaggedCache cache)
        {
            ActualCache = cache;
            RunningContext = runningContext;
            CacheExpiration = ResolveCacheExpiration(runningContext);

            token = new TokenCacheVisitor() { KeyPrefix = "Tkn", Owner = this};
            token2 = new Token2CacheVisitor() { KeyPrefix = "Tkn2", Owner = this };
            edata = new EdataCacheVisitor() { KeyPrefix = "Eda", Owner = this };
            criteria = new CriteriaCacheVisitor() { KeyPrefix = "Cta", Owner = this };
            criteriaScalars = new CriteriaCacheScalarsVisitor() { KeyPrefix = "Slrs", Owner = this };
            criteriaScalar = new CriteriaCacheScalarVisitor() { KeyPrefix = "Slr", Owner = this };
        }

        /// <summary>
        /// 运行上下文
        /// </summary>
        public IRunningContext RunningContext
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ITaggedCache ActualCache
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据缓存过期时间；null 表示不过期。
        /// </summary>
        public TimeSpan? CacheExpiration
        {
            get;
            private set;
        }

        /// <summary>
        /// 从配置读取数据缓存过期时间（秒）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static TimeSpan? ResolveCacheExpiration(IRunningContext runningContext)
        {
            int seconds = DataConfiguration.DefaultCacheExpirationSeconds;

            try
            {
                DataConfiguration configuration = DataConfiguration.GetCurrent(runningContext.Kernel);
                if (configuration != null)
                {
                    seconds = configuration.CacheExpirationSeconds;
                }
            }
            catch
            {
                // 配置节缺失或不可读时使用默认值
            }

            return seconds > 0 ? TimeSpan.FromSeconds(seconds) : (TimeSpan?)null;
        }

        /// <summary>
        /// 
        /// </summary>
        internal TokenCacheVisitor Token
        {
            get { return token; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal Token2CacheVisitor Token2
        {
            get { return token2; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal EdataCacheVisitor Edata
        {
            get{ return edata; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal CriteriaCacheVisitor Criteria
        {
            get { return criteria; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal CriteriaCacheScalarsVisitor Scalars
        {
            get { return criteriaScalars; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal CriteriaCacheScalarVisitor Scalar
        {
            get { return criteriaScalar; }
        }

        #region 刷新缓存

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        internal void RemoveByTag(string tag)
        {
#if DEBUG
            Debug.AssertIsNotNull(tag);
#endif
            ActualCache.RemoveByTag(tag);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        internal void RemoveByDataKey(DataKey dataKey)
        {
            Debug.Assert(!dataKey.IsEmpty);
            Do(delegate (ITaggedCache cache)
            {
                //
                cache.RemoveByTag(BuildTagByDataKey(dataKey));
                cache.RemoveByTag(BuildTagByEntity(dataKey.EntitySn, DataCacheEntityTagType.Every));
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal void RemoveByEdata(Edata data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
#endif
            Do(delegate (ITaggedCache cache)
            {
                if (data.Entity.HasIdField)
                {
                    cache.RemoveByTag(BuildTagByDataKey(data.DataKey));
                    cache.RemoveByTag(BuildTagByEntity(data.EntitySn, DataCacheEntityTagType.Every));
                }
                else
                {
                    cache.RemoveByTag(BuildTagByEntity(data.EntitySn, DataCacheEntityTagType.Special));
                    cache.RemoveByTag(BuildTagByEntity(data.EntitySn, DataCacheEntityTagType.Every));
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        public void RemoveByEntity(int entitySn)
        {
            Do(delegate (ITaggedCache cache)
            {
                cache.RemoveByTag(BuildTagByEntity(entitySn, DataCacheEntityTagType.Special));
                cache.RemoveByTag(BuildTagByEntity(entitySn, DataCacheEntityTagType.Every));
            });
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 组装实体型标签
        /// </summary>
        /// <param name="entitySn"></param>
        /// <param name="tagType"></param>
        /// <returns></returns>
        internal static string BuildTagByEntity(int entitySn, DataCacheEntityTagType tagType)
        {
            return tagType == DataCacheEntityTagType.Every ? Plain.Serialize(entitySn) : string.Format("{0}#{1}", entitySn, tagType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        internal static string BuildTagByDataKey(DataKey dataKey)
        {
            return dataKey.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        internal static string BuildTagByDataIntKey(DataIntKey dataIntKey)
        {
            return dataIntKey.ToString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        private void Do(Action<ITaggedCache> handler)
        {
            Debug.Assert(handler != null);
            handler(ActualCache);
        }
    }
}

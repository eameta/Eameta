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
using System.Reflection;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPresenceCacheService), typeof(IPresenceKeyService))]
    sealed class PresenceCacheService : AbstractService, IPresenceCacheService
    {
        private ConcurrentDictionary<PresenceKey, PresenceCache> cache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public Presence NullSafeGet(IRunningContext runningContext, PresenceKey key)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(key), key);
            return cache.GetOrAdd(key, (k) =>
                {
                    Presence presence = null;
                    try
                    {
                        presence = key.InternalLoad(runningContext);
                    }
                    catch(Exception ex)
                    {
                        Logger.Error(String.Format("Fail to load {0}.", key.BuildMetaPath()), ex);
                    }
                    return presence == null ? PresenceCache.Empty : new PresenceCache(presence);
                }).Data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Release(PresenceKey key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            cache.TryRemove(key, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presence"></param>
        /// <returns></returns>
        internal bool TryAdd(Presence presence)
        {
            return cache.TryAdd(presence.Key, new PresenceCache(presence));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);
            cache = new ConcurrentDictionary<PresenceKey, PresenceCache>();
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class PresenceCache
        {
            private readonly Presence data;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="data"></param>
            public PresenceCache(Presence data)
            {
                this.data = data;
            }

            public static readonly PresenceCache Empty = new PresenceCache(null);

            public Presence Data
            {
                get { return data; }
            }
        }
    }
}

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
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Ea.Data;
using Ea.Meta;
using Ea.Operational;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IResponderCacheService), typeof (IBentityService), typeof(IOperationService))]
    internal sealed class ResponderCacheService : AbstractPrimaryMetaModelService, IResponderCacheService
    {
        private ConcurrentDictionary<Comb, Cache> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public Responder GetSingle(IRunningContext runningContext, Comb id, Func<IRunningContext, Responder> handler)
        {
            return dictionary.GetOrAdd(id, delegate { return new Cache(id, handler(runningContext)); }).SingleCache;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <param name="processor"></param>
        /// <returns></returns>
        public Dictionary<Comb, Responder> GetMultiple(IRunningContext runningContext, Comb id, Func<IRunningContext, Dictionary<Comb, Responder>> handler, IMultipleResponderProcessor processor)
        {
            return dictionary.GetOrAdd(id, delegate
                {
                    Cache cache = new Cache(id, handler(runningContext));
                    if (processor != null)
                    {
                        processor.Process(runningContext, cache.Items, cache.MultipleCache.Values);
                    }
                    return cache;
                }).MultipleCache;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <param name="processor"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetMultipleItems(IRunningContext runningContext, Comb id, Func<IRunningContext, Dictionary<Comb, Responder>> handler, IMultipleResponderProcessor processor)
        {
            return dictionary.GetOrAdd(id, delegate
                {
                    Cache cache = new Cache(id, handler(runningContext));
                    if (processor != null)
                    {
                        processor.Process(runningContext, cache.Items, cache.MultipleCache.Values);
                    }
                    return cache;
                }).Items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            List<ResponderExtension> responderExtensions = new List<ResponderExtension>();
            foreach (ResponderMold mold in ResponderMold.GetManager(runningContext.Kernel).GetAll())
            {
                if (!mold.Configurable)
                {
                    continue;
                }

                foreach (Responder responder in mold.GetResponders(runningContext))
                {
                    responderExtensions.Add(responder.GetExtension(runningContext));
                }
            }
            return responderExtensions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool IPrimaryMetaModelService.TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            string[] pathSegments = MetaUtil.LastSplit(path, 2);
            Comb moldId = Plain.DeserializeComb(pathSegments[0]);
            Comb responderId = Plain.DeserializeComb(pathSegments[1]);

            ResponderMold mold;
            if (ResponderMold.GetManager(runningContext.Kernel).TryGet(moldId, out mold))
            {
                Responder responder;
                if (mold.InternalTryGetResponder(runningContext, responderId, out responder))
                {
                    model = responder.GetExtension(runningContext);
                    return true;
                }
            }

            model = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            dictionary = new ConcurrentDictionary<Comb, Cache>();
        }

        #region 内嵌类 - 缓存

        private sealed class Cache
        {
            private readonly Comb id;
            private readonly Responder singleCache;
            private readonly Dictionary<Comb, Responder> multipleCache;
            private readonly Dictionary<string, object> items = new Dictionary<string, object>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="singleCache"></param>
            public Cache(Comb id, Responder singleCache)
            {
                this.id = id;
                this.singleCache = singleCache;
            }


            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="multipleCache"></param>
            public Cache(Comb id, Dictionary<Comb, Responder> multipleCache)
            {
                this.id = id;
                this.multipleCache = multipleCache;
            }

            /// <summary>
            /// 
            /// </summary>
            public Dictionary<string, object> Items
            {
                get { return items; }
            }

            /// <summary>
            /// 
            /// </summary>
            public Dictionary<Comb, Responder> MultipleCache
            {
                get { return multipleCache; }
            }

            /// <summary>
            /// 
            /// </summary>
            public Responder SingleCache
            {
                get { return singleCache; }
            }
        }

        #endregion
    }
}
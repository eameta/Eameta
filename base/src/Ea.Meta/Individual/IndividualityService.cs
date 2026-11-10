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

using Ea.Data;
using Ea.Data.Command;
using Quartz.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IIndividualityService))]
    internal class IndividualityService: AbstractService, IIndividualityService
    {
        private static readonly object Null = new object();

        private ConcurrentDictionary<string, object> cache;

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        public bool TryGet<T>(IRunningContext runningContext, DataKey userKey, string target, out T individuality) where T: Individuality, new()
        {
            string cacheKey = Individuality.BuildCacheKey<T>(userKey, target);
            if (TryGet<T>(cacheKey, out individuality))
            {
                return true;
            }

            Edata data = Individuality.Load(runningContext, Util.GetTypeFixedId(typeof(T)), userKey, target);
            object cachedData;
            if (data != null)
            {
                IndividualityBentitySpec bentitySpec = BentitySpec.Get<IndividualityBentitySpec>(runningContext);
                try
                {
                    string content = data.GetString(bentitySpec.ContentBfield.EntityFieldName);
                    if (typeof(T).IsAssignableTo(typeof(ISerializationIndividuality)))
                    {
                        ISerializationIndividuality si = (ISerializationIndividuality)new T();
                        si.Deserialize(runningContext.Kernel, bentitySpec, data);
                        cachedData = si;
                    }
                    else
                    {
                        cachedData = XmlUtil.Deserialize(runningContext.Kernel, content);
                    }
                    Individuality typedData = (Individuality)cachedData;
                    typedData.Target = data.GetString(bentitySpec.TargetBfield.EntityFieldName);
                    typedData.UserKey = data.GetDataKey(bentitySpec.UserBfield.EntityBicite);
                    typedData.Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    Logger.Warn($"{userKey} {target}", ex);
                    cachedData = Null;
                }
            }
            else
            {
                cachedData = Null;
            }

            if (cache.TryAdd(cacheKey, cachedData))
            {
                bool result = !ReferenceEquals(cachedData, Null);
                individuality = result ?  (T)cachedData :default(T);
                return result;
            }

            return TryGet<T>(cacheKey, out individuality);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKey"></param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        private bool TryGet<T>(string cacheKey, out T individuality) where T : Individuality
        {
            object cachedData;
            if (cache.TryGetValue(cacheKey, out cachedData))
            {
                if (ReferenceEquals(cachedData, Null))
                {
                    individuality = default(T);
                    return false;
                }

                individuality = (T)cachedData;
                return true;
            }

            individuality = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="individuality"></param>
        public void Save(IRunningContext runningContext, Individuality individuality)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(individuality), individuality);

            IndividualityBentitySpec bentitySpec = BentitySpec.Get<IndividualityBentitySpec>(runningContext);
            Comb typeId = Util.GetTypeFixedId(individuality.GetType());
            Edata data = Individuality.Load(runningContext, typeId, individuality.UserKey, individuality.Target);
            if (data == null)
            {
                data = bentitySpec.Bentity.CreateNew(runningContext, true);
                data.SetDataKey(bentitySpec.UserBfield.EntityBicite, individuality.UserKey);
                data[bentitySpec.TypeIdBfield.EntityFieldName] = typeId;
                data[bentitySpec.TargetBfield.EntityFieldName] = individuality.Target;
                data[bentitySpec.ContentBfield.EntityFieldName] = Serialize(runningContext.Kernel, individuality);
                // 新增
                EdataAddCommand.Execute(runningContext, data);
            }
            else
            {
                data[bentitySpec.ContentBfield.EntityFieldName] = Serialize(runningContext.Kernel, individuality);
                // 修改
                EdataModifyCommand.Execute(runningContext, data);
            }

            cache.TryRemove(Individuality.BuildCacheKey(individuality.UserKey, individuality.Target, individuality.GetType()), out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="individuality"></param>
        public void Delete(IRunningContext runningContext, Individuality individuality)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(individuality), individuality);

            Comb typeId = Util.GetTypeFixedId(individuality.GetType());
            Individuality.Delete(runningContext, typeId, individuality.UserKey, individuality.Target);
            cache.TryRemove(Individuality.BuildCacheKey(individuality.UserKey, individuality.Target, individuality.GetType()), out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        private static string Serialize(Kernel kernel, Individuality individuality)
        {
            if (individuality is ISerializationIndividuality si)
            {
                return si.Serialize(kernel);
            }
            else
            {
                return XmlUtil.Serialize(kernel, individuality);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);
            cache = new ConcurrentDictionary<string, object>();
        }
    }
}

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

using Ea.Authorization;
using Ea.Properties;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IDataIslandService))]
    internal sealed class DataIslandService : AbstractService, IDataIslandService
    {
        private IDataIslandPersistence persistence;
        private MemoryCache cache;

        /// <summary>
        /// 
        /// </summary>
        internal IDataIslandPersistence Persistence
        {
            get => persistence;
        }

        /// <summary>
        /// 直接创建数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IDataIsland Create(IRunningContext runningContext)
        {
            IDataIsland dataIsland = new DataIsland(Comb.NewComb(), GetCurrentUserKey());
            cache.Set(dataIsland.Id, dataIsland, CreateEntryOptions(dataIsland));
            return dataIsland;
        }

        /// <summary>
        /// 获取数据岛（找不到时抛出异常）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public IDataIsland Get(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            IDataIsland dataIsland;
            DataKey currentUserKey = GetCurrentUserKey();

            if (cache.TryGetValue(id, out dataIsland))
            {
                EnsureCreator(dataIsland, currentUserKey);
                return dataIsland;
            }

            if (persistence.TryGet(runningContext, id, out dataIsland))
            {
                EnsureCreator(dataIsland, currentUserKey);
                cache.Set(dataIsland.Id, dataIsland, CreateEntryOptions(dataIsland));
                return dataIsland;
            }

            throw new DataIslandException(string.Format("Cannot find DataIsland by id {0}.", id));
        }

        /// <summary>
        /// 获取数据岛（没有时自动创建）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public IDataIsland EnsureGet(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            IDataIsland dataIsland;
            DataKey currentUserKey = GetCurrentUserKey();

            if (cache.TryGetValue(id, out dataIsland))
            {
                EnsureCreator(dataIsland, currentUserKey);
                return dataIsland;
            }

            if (persistence.TryGet(runningContext, id, out dataIsland))
            {
                EnsureCreator(dataIsland, currentUserKey);
                cache.Set(dataIsland.Id, dataIsland, CreateEntryOptions(dataIsland));
                return dataIsland;
            }

            dataIsland = new DataIsland(id, currentUserKey);
            persistence.Save(runningContext, dataIsland);
            cache.Set(id, dataIsland, TimeSpan.FromDays(1));
            return dataIsland;
        }

        /// <summary>
        /// 获取当前用户标识（作为数据岛创建人）
        /// </summary>
        /// <returns></returns>
        internal static DataKey GetCurrentUserKey()
        {
            return Principal.Current.Identity.UserKey;
        }

        /// <summary>
        /// 判断当前用户是否为数据岛创建人
        /// </summary>
        /// <param name="dataIsland"></param>
        /// <param name="currentUserKey"></param>
        /// <returns></returns>
        internal static bool IsCreator(IDataIsland dataIsland, DataKey currentUserKey)
        {
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);
            return dataIsland.Creator == currentUserKey;
        }

        /// <summary>
        /// 确保当前用户为数据岛创建人，否则抛出未授权异常
        /// </summary>
        /// <param name="dataIsland"></param>
        /// <param name="currentUserKey"></param>
        internal static void EnsureCreator(IDataIsland dataIsland, DataKey currentUserKey)
        {
            if (!IsCreator(dataIsland, currentUserKey))
            {
                throw new UnauthorizedException(Formatter.String(Resources.Ex_Ea_Data_DataIsland_NotCreator, dataIsland.Id));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        private static MemoryCacheEntryOptions CreateEntryOptions(IDataIsland dataIsland)
        {
            return new MemoryCacheEntryOptions().SetSize(1).SetAbsoluteExpiration(TimeSpan.FromDays(1));
        }

        /// <summary>
        /// 尝试获取数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="island"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland island)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            if (cache.TryGetValue(id, out island) && IsCreator(island, GetCurrentUserKey()))
            {
                return true;
            }

            island = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        public void Save(IRunningContext runningContext, IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);
            EnsureCreator(dataIsland, GetCurrentUserKey());
            persistence.Save(runningContext, dataIsland);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        public async Task SaveAsync(IRunningContext runningContext, IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);
            EnsureCreator(dataIsland, GetCurrentUserKey());
            await persistence.SaveAsync(runningContext, dataIsland);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            // 数据岛属于短效临时数据，放在run目录中（区别于缓存数据）
            // 分布式部署时，应采用分布式内存服务统一存储
            string objectPoolKey = "DataIsland.db";
            persistence = (DataIslandFilePersistence)runningContext.Kernel.ObjectPool.EnsureGet(objectPoolKey, () => new DataIslandFilePersistence(Path.Combine(runningContext.Kernel.Properties.RunDirectory, objectPoolKey)));

            KernelConfiguration configuration = KernelConfiguration.GetCurrent(runningContext.Kernel);
            MemoryCacheOptions cacheOptions = new MemoryCacheOptions
            {
                SizeLimit = configuration.DataIslandCacheSizeLimit
            };
            
            cache = new MemoryCache(cacheOptions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStop(IRunningContext runningContext)
        {
            base.OnStop(runningContext);
            persistence = null;
            cache = null;
        }
    }
}
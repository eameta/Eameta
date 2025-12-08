using Microsoft.Extensions.Caching.Memory;
using System;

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
        /// 直接创建数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IDataIsland Create(IRunningContext runningContext)
        {
            IDataIsland dataIsland = new DataIsland(Comb.NewComb());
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

            if (cache.TryGetValue(id, out dataIsland))
            {
                return dataIsland;
            }

            if (persistence.TryGet(runningContext, id, out dataIsland))
            {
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

            if (cache.TryGetValue(id, out dataIsland))
            {
                return dataIsland;
            }

            if (persistence.TryGet(runningContext, id, out dataIsland))
            {
                cache.Set(dataIsland.Id, dataIsland, CreateEntryOptions(dataIsland));
                return dataIsland;
            }

            dataIsland = new DataIsland(id);
            persistence.Save(runningContext, dataIsland);
            cache.Set(id, dataIsland, TimeSpan.FromDays(1));
            return dataIsland;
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
            return cache.TryGetValue(id, out island);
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
            persistence.Save(runningContext, dataIsland);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            persistence = new DataIslandFilePersistence();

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
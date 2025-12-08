using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CachePool
    {
        private readonly ICacheAccessObject accessObject;
        private readonly ConcurrentDictionary<string, Cache> caches;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accessObject"></param>
        internal CachePool(ICacheAccessObject accessObject)
        {
            this.accessObject = accessObject;
            caches = new ConcurrentDictionary<string, Cache>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public T Get<T>(string name) where T: Cache, new()
        {
            return Get<T>(name, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="initial"></param>
        /// <returns></returns>
        public T Get<T>(string name, Action<T> initial) where T : Cache, new()
        {
            return (T)caches.GetOrAdd(name, delegate (string _name)
            {
                T cache = new T()
                {
                    Name = _name,
                    AccessObject = accessObject
                };
                if (initial != null)
                {
                    initial(cache);
                }
                return cache;
            });
        }
    }
}

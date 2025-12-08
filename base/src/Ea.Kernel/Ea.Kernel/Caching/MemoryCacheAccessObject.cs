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
    public sealed class MemoryCacheAccessObject : ICacheAccessObject
    {
        private readonly ConcurrentDictionary<string, CacheItem> dictionary = new ConcurrentDictionary<string, CacheItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public object Get(string key)
        {
            CacheItem cacheItem;
            if (dictionary.TryGetValue(key, out cacheItem))
            {
                return cacheItem.Value;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expirySeconds"></param>
        public void Set(string key, object value, int expirySeconds)
        {
            dictionary.GetOrAdd(key, delegate { return new CacheItem(value, DateTime.Now.AddSeconds(expirySeconds)); });
        }

        #region 缓存项

        /// <summary>
        /// 
        /// </summary>
        private sealed class CacheItem
        {
            private readonly object value;
            private DateTime expiry;

            public CacheItem(object value, DateTime expiry)
            {
                this.value = value;
                this.expiry = expiry;
            }

            /// <summary>
            /// 
            /// </summary>
            public object Value
            {
                get { return value; }
            }

            /// <summary>
            /// 
            /// </summary>
            public DateTime Expiry
            {
                get { return expiry; }
            }
        }

        #endregion
    }
}

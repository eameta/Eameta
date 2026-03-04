using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 任意数据缓存
    /// </summary>
    /// <typeparam name="K"></typeparam>
    /// <typeparam name="V"></typeparam>
    public sealed class AnyCacheVisitor<K, V> : AbstractDataCacheVisitor<K, V>
    {
        /// <summary>
        /// 
        /// </summary>
        public Func<K, V, ICollection<string>> TagsHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(K key, V value)
        {
            ICollection<string> tags = TagsHandler?.Invoke(key, value) ?? Array.Empty<string>();
            SetImpl(EmptyTransaction.Instance, key, value, tags);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Ea.Caching
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCacheVisitor<K, V> : AbstractCacheVisitor
    {
        #region 读取缓存

        /// <summary>
        /// 读取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet( K key, out V value )
        {
            ArgumentValidation.CheckNull( nameof(key), key );
            return TryGetImpl( key, out value );
        }

        /// <summary>
        /// 读取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool TryGetImpl( K key, out V value )
        {
            string cacheKey = BuildKey(key);
            byte[] cacheValue = Cache.Get(cacheKey);

            if (cacheValue == null)
            {
                value = default(V);
                return false;
            }
            else
            {
                value = Deserialize(cacheValue);
                return value != null;
            }
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected virtual V Deserialize(byte[] bytes)
        {
            return (V)Util.Deserialize(typeof(V), bytes);
        }

        #endregion

        #region 写入

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="tags"></param>
        protected void SetImpl( ITransaction transaction, K key, V value, ICollection<string> tags )
        {
            Debug.Assert(value != null );

            Cache.Set( BuildKey(key), Serialize(value), CUtil.Unique<string>(tags));
            if ( transaction != null )
            {
                transaction.DirtyCache(tags);
            }
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual byte[] Serialize(V value)
        {
            return Util.Serialize(value);
        }

        #endregion

        #region 删除缓存

        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="key"></param>
        public void Remove( K key )
        {
            ArgumentValidation.CheckNull( nameof(key), key );
            Cache.Remove(BuildKey(key));
        }

        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCacheVisitor
    {
        /// <summary>
        /// 
        /// </summary>
        public string KeyPrefix
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual ITaggedCache Cache
        {
            get;
        }


        /// <summary>
        /// 组装缓存标识
        /// </summary>
        /// <param name="keyPrefix"></param>
        /// <param name="localKey"></param>
        /// <returns></returns>
        protected string BuildKey(object localKey)
        {
            return string.Concat(KeyPrefix, SEPARATOR, localKey);
        }

        /// <summary>
        /// 
        /// </summary>
        internal const string SEPARATOR = ":";
    }
}
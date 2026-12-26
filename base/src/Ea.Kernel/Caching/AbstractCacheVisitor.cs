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
            return TryGet( key, out value, out _ );
        }

        /// <summary>
        /// 读取缓存，并返回读取时记录的清理纪元（未命中时同样返回）。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="epoch">读取时的清理纪元，用于写回校验</param>
        /// <returns></returns>
        public bool TryGet( K key, out V value, out long epoch )
        {
            ArgumentValidation.CheckNull( nameof(key), key );
            return TryGetImpl( key, out value, out epoch );
        }

        /// <summary>
        /// 读取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool TryGetImpl( K key, out V value )
        {
            return TryGetImpl( key, out value, out _ );
        }

        /// <summary>
        /// 读取缓存，并返回读取时记录的清理纪元（未命中时同样返回）。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="epoch"></param>
        /// <returns></returns>
        protected bool TryGetImpl( K key, out V value, out long epoch )
        {
            string cacheKey = BuildKey(key);
            byte[] cacheValue;

            if (Cache is IEpochTaggedCache epochCache)
            {
                epochCache.TryGet(cacheKey, out cacheValue, out epoch);
            }
            else
            {
                epoch = 0;
                cacheValue = Cache.Get(cacheKey);
            }

            if (cacheValue == null)
            {
                value = default(V);
                return false;
            }

            try
            {
                value = Deserialize(cacheValue);
                return value != null;
            }
            catch (Exception ex)
            {
                // 缓存数据损坏或编码不兼容：移除坏项并按未命中处理，避免命中缓存时直接抛异常
                Log.GetLogger(typeof(AbstractCacheVisitor)).Warn($"Deserialize cache item failed, remove key \"{cacheKey}\".", ex);
                Cache?.Remove(cacheKey);
                value = default(V);
                return false;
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
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="tags"></param>
        protected void SetImpl( ITransaction transaction, K key, V value, ICollection<string> tags )
        {
            SetImpl( transaction, key, value, tags, null );
        }

        /// <summary>
        /// 写入缓存，并校验读取之后是否发生过清理。
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="tags"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        protected void SetImpl( ITransaction transaction, K key, V value, ICollection<string> tags, long? readEpoch )
        {
            SetImpl( transaction, key, value, tags, readEpoch, null );
        }

        /// <summary>
        /// 写入缓存，并校验读取之后是否发生过清理。
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="tags"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        /// <param name="expiration">缓存过期时间；为 null 表示不过期</param>
        protected void SetImpl( ITransaction transaction, K key, V value, ICollection<string> tags, long? readEpoch, TimeSpan? expiration )
        {
            Debug.Assert(value != null );

            bool written;
            if (Cache is IEpochTaggedCache epochCache)
            {
                written = epochCache.Set( BuildKey(key), Serialize(value), CUtil.Unique<string>(tags), readEpoch, expiration );
            }
            else
            {
                Cache.Set( BuildKey(key), Serialize(value), CUtil.Unique<string>(tags), expiration );
                written = true;
            }

            if ( written && transaction != null )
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
            set;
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
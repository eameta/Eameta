using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Token2CacheVisitor : AbstractDataCacheVisitor<DataIntKey, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(ITransaction transaction, DataIntKey key, string value)
        {
            List<string> tags = new List<string>();
            tags.Add(DataCache.BuildTagByDataIntKey(key));
            tags.Add(DataCache.BuildTagByEntity(key.EntitySn, DataCacheEntityTagType.Special));
            SetImpl(transaction, key, value, tags);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override byte[] Serialize(string value)
        {
            return Encoding.UTF8.GetBytes(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override string Deserialize(byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }
    }
}

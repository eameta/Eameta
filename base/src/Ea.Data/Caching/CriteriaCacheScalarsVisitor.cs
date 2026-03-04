using System;
using System.Collections.Generic;
using Ea.Data.Engine;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CriteriaCacheScalarsVisitor : AbstractDataCacheVisitor<string, object[]>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override object[] Deserialize(byte[] bytes)
        {
            return BaseTypeUtil.GetObjects(bytes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="cacheKey"></param>
        /// <param name="value"></param>
        /// <param name="entitySns"></param>
        public void Set(AdoTransaction transaction, string cacheKey, object[] value, ICollection<int> entitySns)
        {
#if DEBUG
            Debug.AssertIsNotNull(value);
            Debug.AssertIsNotNull(entitySns);
#endif

            List<string> tags = new List<string>();
            foreach(int entitySn in entitySns)
            {
                tags.Add(DataCache.BuildTagByEntity(entitySn, DataCacheEntityTagType.Every));
            }
            SetImpl(transaction, cacheKey, value, tags);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override byte[] Serialize(object[] value)
        {
            return BaseTypeUtil.GetBytes(value);
        }
    }
}
using System;
using System.Collections.Generic;
using Ea.Data.Engine;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CriteriaCacheVisitor : AbstractDataCacheVisitor<string, List<Edata>>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override List<Edata> Deserialize(byte[] bytes)
        {
            List<Edata> value = base.Deserialize(bytes);
            if (value != null)
            {
                foreach (Edata data in value)
                {
                    data.Initialize(Owner.RunningContext);
                }
            }
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="cacheKey"></param>
        /// <param name="value"></param>
        /// <param name="entitySns"></param>
        public void Set(AdoTransaction transaction, string cacheKey, List<Edata> value, ICollection<int> entitySns)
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
    }
}
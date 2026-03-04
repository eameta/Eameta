using System;
using System.Collections.Generic;
using Ea.Data.Engine;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class EdataCacheVisitor : AbstractDataCacheVisitor<DataKey, Edata>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override Edata Deserialize(byte[] bytes)
        {
            Edata data = (Edata)base.Deserialize(bytes);
            data.Initialize(Owner.RunningContext);
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="transaction"></param>
        /// <param name="data"></param>
        public void Set(AdoTransaction transaction, Edata data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
#endif
            List<string> tags = new List<string>();
            tags.Add(DataCache.BuildTagByDataKey(data.DataKey));
            tags.Add(DataCache.BuildTagByEntity(data.EntitySn, DataCacheEntityTagType.Special));

            SetImpl(transaction, data.DataKey, data, tags);
        }
    }
}
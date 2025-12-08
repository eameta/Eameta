using System;
using System.Diagnostics;
using Ea.Caching;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataCacheVisitor<K, V> : AbstractCacheVisitor<K, V>
    {
        /// <summary>
        /// 
        /// </summary>
        internal DataCache Owner
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ITaggedCache Cache => Owner.ActualCache;
    }
}
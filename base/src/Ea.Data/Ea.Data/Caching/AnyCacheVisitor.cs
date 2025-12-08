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
    }
}

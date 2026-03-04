using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 按实体缓存数据的范围类型
    /// </summary>
    public enum DataCacheEntityTagType
    {
        /// <summary>
        /// 每一（与每条数据相关，任何数据变化将导致缓存失效）
        /// </summary>
        Every,
        /// <summary>
        /// 指定（与指定数据相关，指定数据变化或全局变化将导致缓存失效）
        /// </summary>
        Special
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 定期失效的缓存应实现的接口
    /// </summary>
    public sealed class ExpirableCache: Cache
    {
        /// <summary>
        /// 过期时长（秒）
        /// </summary>
        public int ExpirySeconds
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void Set(string key, object value)
        {
            AccessObject.Set(BuildFullKey(key), value, ExpirySeconds);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public object Get(string key)
        {
            return AccessObject.Get(BuildFullKey(key));
        }
    }
}

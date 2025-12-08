using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 缓存存取接口
    /// </summary>
    public interface ICacheAccessObject
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expirySeconds"></param>
        void Set(string key, object value, int expirySeconds);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        object Get(string key);
    }
}

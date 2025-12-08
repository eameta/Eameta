using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class Cache
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            internal set;
        }

        /// <summary>
        /// 缓存存取接口
        /// </summary>
        public ICacheAccessObject AccessObject
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localKey"></param>
        /// <returns></returns>
        protected string BuildFullKey(string localKey)
        {
            return string.Format("{0}:{1}", Name, localKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keySegments"></param>
        /// <returns></returns>
        public static string BuildKey(params string[] keySegments)
        {
            return string.Join(":", keySegments);
        }
    }
}

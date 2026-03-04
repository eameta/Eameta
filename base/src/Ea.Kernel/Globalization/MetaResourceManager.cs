using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceManager
    {
        private readonly ConcurrentDictionary<int, MetaResourceCultureManager> cultures; 

        /// <summary>
        /// 
        /// </summary>
        private MetaResourceManager()
        {
            cultures = new ConcurrentDictionary<int, MetaResourceCultureManager>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        public MetaResourceCultureManager GetCulture(CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            return cultures.GetOrAdd(culture.LCID, delegate { return new MetaResourceCultureManager(culture); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public MetaResourceCultureManager GetCulture(int lcid)
        {
            return cultures.GetOrAdd(lcid, delegate { return new MetaResourceCultureManager(Util.GetCultureInfo(lcid)); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static MetaResourceManager GetManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<MetaResourceManager>(delegate { return new MetaResourceManager(); });
        }
    }
}

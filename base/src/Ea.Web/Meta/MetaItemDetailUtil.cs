using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public static class MetaItemDetailUtil
    {
        const string KEY = "IMetaItemDetailProvider/Ea.Web.Meta.MetaItemDetailUtil/5xqpmjnufrcwme641p3n5j8opo";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrl(IRunningContext runningContext, MetaModelSource source, MetaModelKey key)
        {
            IMetaItemDetailProvider provider = GetProvider(runningContext.Kernel).Value;
            if (provider == null)
            {
                return null;
            }
            return provider.Create(runningContext, source, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static ClassNullable<IMetaItemDetailProvider> GetProvider(Kernel kernel)
        {
            return (ClassNullable<IMetaItemDetailProvider>)kernel.ObjectPool.EnsureGet(KEY, delegate
                    {
                        IList<Type> types = kernel.Extension.SimpleClass(AddinTypes.Web, typeof(IMetaItemDetailProvider)).Types;
                        if (types.Count == 0)
                        {
                            return new ClassNullable<IMetaItemDetailProvider>(null);
                        }
                        return new ClassNullable<IMetaItemDetailProvider>(kernel.CreateInstance<IMetaItemDetailProvider>(types[0]));
                    });
        }
    }
}

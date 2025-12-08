using System;
using System.Collections.Generic;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class QueryStringFillingItemFactoryManager
    {
        private readonly Dictionary<Type, QueryStringFillingItemFactory> dictionary = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private QueryStringFillingItemFactoryManager(Kernel kernel)
        {
            foreach (QueryStringFillingItemFactory factory in kernel.Extension.CreateInstances<QueryStringFillingItemFactory>())
            {
                dictionary.Add(factory.ItemType, factory);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemType"></param>
        /// <returns></returns>
        public QueryStringFillingItemFactory Get(Type itemType)
        {
            return dictionary[itemType];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static QueryStringFillingItemFactoryManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<QueryStringFillingItemFactoryManager>(() => new QueryStringFillingItemFactoryManager(kernel));
        }
    }
}

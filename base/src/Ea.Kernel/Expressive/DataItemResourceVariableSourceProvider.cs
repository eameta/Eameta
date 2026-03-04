using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DataItemResourceVariableSourceProvider : IVariableSourceResourceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        bool IVariableSourceResourceProvider.TryGet(string name, out DataItemResource dataItemResource)
        {
            DataItemResource item;
            if (TryGet(name, out item))
            {
                if (item.IsVariableSource)
                {
                    dataItemResource = item;
                    return true;
                }
            }
            dataItemResource = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        protected abstract bool TryGet(string name, out DataItemResource dataItemResource);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IEnumerable<DataItemResource>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerator<DataItemResource> GetEnumerator();
    }
}

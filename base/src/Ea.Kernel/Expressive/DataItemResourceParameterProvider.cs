using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DataItemResourceParameterProvider : IParameterResourceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        bool IParameterResourceProvider.TryGet(string name, out IParameter parameter)
        {
            DataItemResource item;
            if (TryGet(name, out item))
            {
                parameter = new DataItemResourceParameterWrapper(item);
                return true;
            }
            parameter = null;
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
        IEnumerator<IParameter> IEnumerable<IParameter>.GetEnumerator()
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
        protected abstract IEnumerator<IParameter> GetEnumerator();
    }
}

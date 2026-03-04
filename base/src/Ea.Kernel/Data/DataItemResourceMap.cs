using Ea.Expressive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 支持别名的<see cref="DataItemResource"/>集合，后加入的覆盖先加入的别名
    /// </summary>
    public sealed class DataItemResourceMap: IEnumerable<DataItemResource>
    {
        private readonly Dictionary<string, DataItemResource> globals = new ();
        private readonly Dictionary<string, DataItemResource> aliases = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        public void Add(DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(dataItemResource), dataItemResource);
            globals.Add(dataItemResource.GlobalName, dataItemResource);
            if (dataItemResource.HasAlias)
            {
                aliases[dataItemResource.Alias] = dataItemResource;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aliasOrGlobalName"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        public bool TryGetValue(string aliasOrGlobalName, out DataItemResource dataItemResource)
        {
            return aliases.TryGetValue(aliasOrGlobalName, out dataItemResource) || globals.TryGetValue(aliasOrGlobalName, out dataItemResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aliasOrGlobalName"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGetValue(string aliasOrGlobalName, out IParameter parameter)
        {
            DataItemResource dataItemResource;
            if ( aliases.TryGetValue(aliasOrGlobalName, out dataItemResource) || globals.TryGetValue(aliasOrGlobalName, out dataItemResource))
            {
                parameter = new DataItemResourceParameterWrapper(dataItemResource);
                return true;
            }

            parameter = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> GetEnumerator()
        {
            return globals.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return globals.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<IParameter> GetParameterEnumerator()
        {
            return new DataItemResourceParameterEnumerator(globals.Values.GetEnumerator());
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DataItemResourceParameterEnumerator : IEnumerator<IParameter>
        {
            private readonly IEnumerator<DataItemResource> enumerator;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="enumerator"></param>
            public DataItemResourceParameterEnumerator(IEnumerator<DataItemResource> enumerator)
            {
                this.enumerator = enumerator;
            }

            /// <summary>
            /// 
            /// </summary>
            public IParameter Current => enumerator.Current == null ? null : new DataItemResourceParameterWrapper(enumerator.Current);

            /// <summary>
            /// 
            /// </summary>
            object IEnumerator.Current => enumerator.Current == null ? null : new DataItemResourceParameterWrapper(enumerator.Current);

            /// <summary>
            /// 
            /// </summary>
            /// <exception cref="NotImplementedException"></exception>
            public void Dispose()
            {
                enumerator.Dispose();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            /// <exception cref="NotImplementedException"></exception>
            public bool MoveNext()
            {
                return enumerator.MoveNext();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <exception cref="NotImplementedException"></exception>
            public void Reset()
            {
                enumerator.Reset();
            }
        }
    }
}

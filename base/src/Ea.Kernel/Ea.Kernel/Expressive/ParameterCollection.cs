using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ParameterCollection: IEnumerable<IParameter>
    {
        private readonly Dictionary<string, IParameter> dictionary = new Dictionary<string, IParameter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameters"></param>
        public ParameterCollection(params IParameter[] parameters)
        {
            foreach(IParameter parameter in parameters)
            {
                dictionary.Add(parameter.Name, parameter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGet(string name, out IParameter parameter)
        {
            return dictionary.TryGetValue(name, out parameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IParameter> IEnumerable<IParameter>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}

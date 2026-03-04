using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EmptyParameterResourceProvider : IParameterResourceProvider
    {
        private readonly List<IParameter> list = new List<IParameter>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<IParameter> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGet(string name, out IParameter parameter)
        {
            parameter = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}

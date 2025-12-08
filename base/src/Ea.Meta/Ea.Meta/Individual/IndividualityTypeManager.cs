using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class IndividualityTypeManager
    {
        readonly Dictionary<Comb, Type> idMap = new Dictionary<Comb, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private IndividualityTypeManager(Kernel kernel)
        {
            foreach (Type type in kernel.Extension.ConcreteClass(typeof(Individuality)).Types)
            {
                idMap.Add(Util.GetTypeFixedId(type), type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Type type)
        {
            return idMap.TryGetValue(id, out type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static IndividualityTypeManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<IndividualityTypeManager>(() => new IndividualityTypeManager(kernel));
        }
    }
}

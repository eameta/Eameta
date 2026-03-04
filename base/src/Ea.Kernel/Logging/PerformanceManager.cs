using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PerformanceManager
    {
        private readonly Dictionary<Comb, IPerformance> dictionary = new Dictionary<Comb, IPerformance>();
        private readonly IList<IPerformance> list;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private PerformanceManager(Kernel kernel)
        {
            List<IPerformance> list = new List<IPerformance>();
            foreach(IPerformance performance in kernel.Extension.CreateInstances<IPerformance>())
            {
                dictionary.Add(performance.Id, performance);
                list.Add(performance);
            }

            list.Sort((p1, p2) => String.Compare(p1.GetDisplayName(kernel), p2.GetDisplayName(kernel)));
            this.list = list.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IPerformance> Performances
        {
            get { return list; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IPerformance Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="performance"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out IPerformance performance)
        {
            return dictionary.TryGetValue(id, out performance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static PerformanceManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<PerformanceManager>(() => new PerformanceManager(kernel));
        }
    }
}

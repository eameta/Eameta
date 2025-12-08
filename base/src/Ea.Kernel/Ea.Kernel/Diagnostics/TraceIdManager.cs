using Ea.Concurrent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TraceIdManager
    {
        /// <summary>
        /// 
        /// </summary>
        private TraceIdManager()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Comb Next()
        {
            return Comb.NewComb();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static TraceIdManager Instance
        {
            get;
        } = new TraceIdManager();
    }
}

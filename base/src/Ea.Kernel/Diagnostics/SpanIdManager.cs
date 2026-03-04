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
    public sealed class SpanIdManager
    {
        readonly ConcurrentInt64Counter counter;

        /// <summary>
        /// 
        /// </summary>
        private SpanIdManager()
        {
            counter = new ConcurrentInt64Counter(DateTimeUtil.GetTicksFromBirthday());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long Next()
        {
            return counter.Increment();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static SpanIdManager Instance
        {
            get;
        } = new SpanIdManager();
    }
}

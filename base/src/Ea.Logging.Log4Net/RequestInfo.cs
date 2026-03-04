using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class RequestInfo
    {
        private long counter;

        /// <summary>
        /// 
        /// </summary>
        public long Counter
        {
            get { return counter; }
            set { counter = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Add()
        {
            counter++;
        }
    }
}

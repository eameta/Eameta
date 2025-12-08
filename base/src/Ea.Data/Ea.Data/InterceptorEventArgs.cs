using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class InterceptorEventArgs
    {
        private readonly Edata data;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal InterceptorEventArgs(Edata data)
        {
            this.data = data;
        }

        /// <summary>
        /// 
        /// </summary>
        public Edata Data
        {
            get { return data; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogLevelInfo
    {
        private long counter;
        private int error;
        private int fatal;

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
        public int Error
        {
            get { return error; }
            set { error = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Fatal
        {
            get { return fatal; }
            set { fatal = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Add()
        {
            counter++;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void AddError()
        {
            Interlocked.Increment(ref counter);
            error++;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void AddFatal()
        {
            Interlocked.Increment(ref counter);
            fatal++;
        }
    }
}

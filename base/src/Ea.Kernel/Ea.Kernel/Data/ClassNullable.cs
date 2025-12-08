using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ClassNullable<T> where T: class
    {
        private readonly T value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ClassNullable(T value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public T Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsNull
        {
            get { return value == null; }
        }
    }
}

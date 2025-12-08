using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class RightItemRight
    {
        /// <summary>
        /// 
        /// </summary>
        protected RightItemRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        protected RightItemRight(Comb id)
        {
            Id = id;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Value
        {
            get;
            set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization.Data;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class RightItemExtensiveRight : RightItemRight
    {
        private IRightItemExtensiveRights container;

        /// <summary>
        /// 
        /// </summary>
        protected RightItemExtensiveRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        protected RightItemExtensiveRight(Comb id): base(id)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        internal IRightItemExtensiveRights Container
        {
            private get { return container; }
            set { container = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ModuleRight ModuleRight
        {
            get { return Container.Owner; }
        }
    }
}

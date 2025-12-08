using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class RightItemExtensiveRightCollection<T>: RightItemRightCollection<T>, IRightItemExtensiveRights where T: RightItemExtensiveRight
    {
        private readonly ModuleRight owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        protected RightItemExtensiveRightCollection(ModuleRight owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public ModuleRight Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(T item)
        {
            item.Container = this;
        }
    }
}

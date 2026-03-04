using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(OperationRight), false)]
    public sealed class OperationRightCollection : RightItemExtensiveRightCollection<OperationRight>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal OperationRightCollection(ModuleRight owner) : base(owner)
        {
        }
    }
}

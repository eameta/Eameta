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
    [XmlSerializable]
    [GuidAttribute("d9d67403-103e-4736-93c1-3d4eca6e51fb")] //0374d6d93e10364793c13d4eca6e51fb
    public sealed class PurviewPointOperationRight : RightItemRight
    {
        /// <summary>
        /// 
        /// </summary>
        public PurviewPointOperationRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPointId"></param>
        public PurviewPointOperationRight(Comb purviewPointId): base(purviewPointId)
        {
        }
    }
}

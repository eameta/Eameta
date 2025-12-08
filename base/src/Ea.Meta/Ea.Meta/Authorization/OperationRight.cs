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
    [GuidAttribute("dbd67403-d638-44ad-a62d-8020a6ccf6ac")] //0374d6db38d6ad44a62d8020a6ccf6ac
    public sealed class OperationRight: RightItemExtensiveRight
    {
        /// <summary>
        /// 
        /// </summary>
        public OperationRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        public OperationRight(Comb operationId): base(operationId)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(PurviewPointOperationRight), false)]
    public sealed class PurviewPointOperationRightCollection: RightItemRightCollection<PurviewPointOperationRight>
    {
    }
}

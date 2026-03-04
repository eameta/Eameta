using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(SingleType))]
    [XmlSerializable]
    [GuidAttribute("b98a8903-8657-49fc-9f0c-28a6c0280cf2")] //03898ab95786fc499f0c28a6c0280cf2
    public sealed class SingleBfield : AbstractSingleBfield
    {
    }
}

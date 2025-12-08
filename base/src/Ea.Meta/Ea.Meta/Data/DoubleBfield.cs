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
    [ViewCreation(typeof(DoubleType))]
    [XmlSerializable]
    [GuidAttribute("b58a8903-6f06-4fc8-a792-81242bbb5ba9")] //03898ab5066fc84fa79281242bbb5ba9
    public sealed class DoubleBfield : AbstractDoubleBfield
    {
    }
}

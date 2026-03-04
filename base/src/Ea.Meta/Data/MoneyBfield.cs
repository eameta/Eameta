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
    [ViewCreation(typeof(DecimalType), Precision = 19, Scale = 2)]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("99d77403-0048-4888-b97c-27e72da75e98")] //0374d79948008848b97c27e72da75e98
    public sealed class MoneyBfield : AbstractDecimalBfield
    {
    }
}

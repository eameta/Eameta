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
    [ViewCreation(typeof(DecimalType), Precision = 19, Scale = 4)]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("96d77403-6f3b-467a-85bf-1281bb2d2488")] //0374d7963b6f7a4685bf1281bb2d2488
    public sealed class DecimalBfield : AbstractDecimalBfield
    {
    }
}

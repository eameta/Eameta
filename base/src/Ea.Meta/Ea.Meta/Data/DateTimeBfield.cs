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
    [ViewCreation(typeof(DateTimeType))]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("96d77403-e80d-48be-a23e-831570ba5b7e")] //0374d7960de8be48a23e831570ba5b7e
    public sealed class DateTimeBfield : AbstractDateTimeBfield
    {
    }
}

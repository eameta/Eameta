using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 时刻业务元素，从凌晨起的秒数
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("9bd77403-8b5b-4195-9427-4eccfa752e01")] //0374d79b5b8b954194274eccfa752e01
    public sealed class TimeBfield : AbstractInt32Bfield
    {
    }
}

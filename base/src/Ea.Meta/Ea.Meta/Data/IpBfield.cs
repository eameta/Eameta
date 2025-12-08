using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// IP字段（文本型）
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(StringType), Length = MAX_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("03e17803-3052-46a3-aa03-099ac300a42e")] //0378e1035230a346aa03099ac300a42e
    public sealed class IpBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public new const int MAX_LENGTH = 39;

        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 3;
    }
}

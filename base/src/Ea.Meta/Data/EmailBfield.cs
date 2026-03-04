using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 电子邮件地址字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [ViewCreation(typeof(StringType), Length = INITIAL_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("8ada6c03-0a43-4898-9594-013a6591ea45")] //036cda8a430a98489594013a6591ea45
    public sealed class EmailBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public const int EMAIL_MAX_LENGTH = 254;
        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 6;
        /// <summary>
        /// 
        /// </summary>
        public const int INITIAL_LENGTH = 64;

    }
}

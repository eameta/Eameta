using Ea.Data.Primitive;
using Ea.Text;
using Ea.Xml;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ViewCreation(typeof(StringType), Length = 60)]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("9bd77403-2029-42ca-842b-1a27ec9f4de1")] //0374d79b2920ca42842b1a27ec9f4de1
    public sealed class TextBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public TextBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public TextBfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 文本格式
        /// </summary>
        public TextFormatting Formatting
        {
            get;
            set;
        }
    }
}

using System.Runtime.InteropServices;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [XmlSerializable]
    [GuidAttribute("a0da6c03-ff6c-48ed-8067-179a35090d16")] //036cdaa06cffed488067179a35090d16
    public sealed class Ip4Bfield : AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Ip4Bfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public Ip4Bfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        public override object Zero
        {
            get { return (uint)0; }
        }
    }
}
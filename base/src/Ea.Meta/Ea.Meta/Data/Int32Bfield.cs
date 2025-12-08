using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ViewCreation(typeof(Int32Type))]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("97d77403-3441-4e24-a703-acdf56e1d3c9")] //0374d7974134244ea703acdf56e1d3c9
    public sealed class Int32Bfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Int32Bfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public Int32Bfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }
    }
}
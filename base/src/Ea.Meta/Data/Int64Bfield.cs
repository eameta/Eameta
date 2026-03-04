using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(Int64Type))]
    [XmlSerializable]
    [GuidAttribute("97d77403-a174-4e09-9bbc-481024ee2133")] //0374d79774a1094e9bbc481024ee2133
    public sealed class Int64Bfield : AbstractInt64Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Int64Bfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public Int64Bfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }
    }
}
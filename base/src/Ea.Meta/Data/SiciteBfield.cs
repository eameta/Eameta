using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Cite)]
    [XmlSerializable]
    [GuidAttribute("9ad77403-7e4d-4abd-a0ad-0b41b12ec461")] //0374d79a4d7ebd4aa0ad0b41b12ec461
    public sealed class SiciteBfield : AbstractSiciteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public SiciteBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entitySiciteName"></param>
        public SiciteBfield(string name, string entitySiciteName)
        {
            Name = name;
            EntityCiteName = entitySiciteName;
        }
    }
}

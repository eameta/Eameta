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
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(CombType))]
    [XmlSerializable]
    [GuidAttribute("e6d77403-18d7-42b3-8fe5-d4204b31ed28")] //0374d7e6d718b3428fe5d4204b31ed28
    public sealed class CombBfield : AbstractCombBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public CombBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public CombBfield(string name, string entityFieldName)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(entityFieldName), entityFieldName);
            Name = name;
            EntityFieldName = entityFieldName;
            EnableQuery = false;
            EnableOrdering = false;
        }
    }
}

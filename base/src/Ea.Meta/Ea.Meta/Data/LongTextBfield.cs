using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 长文本
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("98d77403-5e99-4b71-9058-27560b4b8f45")] //0374d798995e714b905827560b4b8f45
    public sealed class LongTextBfield : AbstractLongTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public LongTextBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public LongTextBfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableOrdering
        {
            get => false;
            set { }
        }
    }
}

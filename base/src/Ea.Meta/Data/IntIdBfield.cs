using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("98d77403-601e-434b-829b-c28aa0ea4616")] //0374d7981e604b43829bc28aa0ea4616
    public sealed class IntIdBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public IntIdBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public IntIdBfield(string name, string entityFieldName)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(entityFieldName), entityFieldName);
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            base.FillInitialValue(runningContext, expressionContext, data);
            data[EntityFieldName] = Inquiry.GetMaxIntId(runningContext, Parent.Entity) + 1;
        }
    }
}

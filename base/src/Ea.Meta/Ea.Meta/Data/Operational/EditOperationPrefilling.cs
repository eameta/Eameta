using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c9439203-4d5d-4a6b-862b-3cc0750da0b9")] //039243c95d4d6b4a862b3cc0750da0b9
    public sealed class EditOperationPrefilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EditOperation Parent
        {
            get { return (EditOperation)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string TargetSourcePrefix => Parent.Bentity.SourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(EditOperation.Prefilling));
        }
    }
}

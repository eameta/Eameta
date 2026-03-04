using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("61218403-c59a-4717-a4a7-acd5a241cfa4")] //038421619ac51747a4a7acd5a241cfa4
    public sealed class PredefinedBentityFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PredefinedFilling Parent
        {
            get { return (PredefinedFilling)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.TargetBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string TargetSourcePrefix => Parent.TargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(PredefinedFilling.Filling));
        }
    }
}

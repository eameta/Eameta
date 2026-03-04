using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("95d77403-4d62-493d-a02c-90feaaaca446")] //0374d795624d3d49a02c90feaaaca446
    public sealed class DependentComputingTargetFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DependentComputing Parent
        {
            get { return (DependentComputing)ParentModel; }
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
        public override string DefaultSourceSourcePrefix
        {
            get { return Parent.SourceSourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(DependentComputing.Filling));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.FeatureExtract
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("4ae09503-3455-4fa9-add9-17508dc800c9")] //0395e04a5534a94fadd917508dc800c9
    public sealed class FeatureExtractComputingTargetFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public FeatureExtractPoint Parent
        {
            get { return (FeatureExtractPoint)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.Parent.TargetBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string TargetSourcePrefix => Parent.Parent.TargetSourcePrefix;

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
            return SecondaryMetaModelPathSegment.Create(nameof(FeatureExtractPoint.Filling));
        }
    }
}

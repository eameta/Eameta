using System.Runtime.InteropServices;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Guid("c8d57403-526a-49aa-82b6-967ac912145d")] //0374d5c86a52aa4982b6967ac912145d
    public sealed class BfieldIntercomputationItemFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BfieldIntercomputationItem Parent
        {
            get { return (BfieldIntercomputationItem)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.Parent.Intercomputation.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string TargetSourcePrefix => Parent.Parent.Intercomputation.HostSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        [XmlIgnore]
        public override string DefaultSourceSourcePrefix
        {
            get { return Parent.Parent.SourceSourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BfieldIntercomputationItem.Filling));
        }
    }
}
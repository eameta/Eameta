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
    [GuidAttribute("74d29403-4ba0-41b4-bbc1-8e29730b7605")] //0394d274a04bb441bbc18e29730b7605
    public sealed class BentityIntercomputationFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityIntercomputation Parent
        {
            get { return (BentityIntercomputation)ParentModel; }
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
        public override string TargetSourcePrefix => Parent.HostSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        [XmlIgnore]
        public override string DefaultSourceSourcePrefix
        {
            get { return Parent.HostSourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityIntercomputation.Filling));
        }
    }
}
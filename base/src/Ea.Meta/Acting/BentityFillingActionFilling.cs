using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bcd57403-1ade-4e2b-93c7-89f49c560d19")] //0374d5bcde1a2b4e93c789f49c560d19
    public sealed class BentityFillingActionFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityFillingAction Parent
        {
            get { return (BentityFillingAction)ParentModel; }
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
            return SecondaryMetaModelPathSegment.Create(nameof(BentityFillingAction.Filling));
        }
    }
}

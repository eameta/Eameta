using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 修改面板的预装填
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1ab89603-16d2-4819-bd85-775b7404ca57")] //0396b81ad2161948bd85775b7404ca57
    public sealed class ModifyOperationEdataPanelPrefilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ModifyOperationEdataPanel Parent
        {
            get { return (ModifyOperationEdataPanel)ParentModel; }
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
        public override string TargetSourcePrefix => Parent.PrefillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ModifyOperationEdataPanel.Prefilling));
        }
    }
}

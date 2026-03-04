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
    /// 新增面板的预装填
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("444e7603-f5af-456c-9ca3-f05e71819602")] //03764e44aff56c459ca3f05e71819602
    public sealed class AddOperationEdataPanelPrefilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AddOperationEdataPanel Parent
        {
            get { return (AddOperationEdataPanel)ParentModel; }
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
            return SecondaryMetaModelPathSegment.Create(nameof(AddOperationEdataPanel.Prefilling));
        }
    }
}

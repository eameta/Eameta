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
    /// 新增按钮的预装填
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8d056d03-cfe4-49aa-9ada-bd26c77c60e4")] //036d058de4cfaa499adabd26c77c60e4
    public sealed class AddOperationButtonFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AddOperationButton Parent
        {
            get { return (AddOperationButton)ParentModel; }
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
        public override string TargetSourcePrefix => Parent.FillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(AddOperationButton.Filling));
        }
    }
}

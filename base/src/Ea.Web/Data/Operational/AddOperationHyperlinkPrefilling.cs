using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 新增链接的预装填
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("90056d03-ce31-4328-b047-0ebd5f75e222")] //036d059031ce2843b0470ebd5f75e222
    public sealed class AddOperationHyperlinkPrefilling: BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AddOperationHyperlink Parent
        {
            get { return (AddOperationHyperlink)ParentModel; }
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
        public override ExpressionResource ExpressionResource => Parent.PrefillingExpressionResource;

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
            return SecondaryMetaModelPathSegment.Create(nameof(AddOperationHyperlink.Prefilling));
        }
    }
}

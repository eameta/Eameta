using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class OrgSpecificationMetaModelProvider: AbstractSingletonMetaModelProvider<OrgSpecification, IOrgService>
    {
        /// <summary>
        /// 
        /// </summary>
        public OrgSpecificationMetaModelProvider()
            : base(OrgSpecification.META_PATH)
        {
        }
    }
}

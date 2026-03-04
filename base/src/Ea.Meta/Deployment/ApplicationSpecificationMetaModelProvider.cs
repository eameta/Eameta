using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ApplicationSpecificationMetaModelProvider : AbstractSingletonMetaModelProvider<ApplicationSpecification, IApplicationSpecificationService>
    {
        /// <summary>
        /// 
        /// </summary>
        public ApplicationSpecificationMetaModelProvider()
            : base(ApplicationSpecification.META_PATH)
        {
        }
    }
}

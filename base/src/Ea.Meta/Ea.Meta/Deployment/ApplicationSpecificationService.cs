using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IApplicationSpecificationService))]
    sealed class ApplicationSpecificationService : AbstractSingletonMetaModelService<ApplicationSpecification>, IApplicationSpecificationService
    {
    }
}

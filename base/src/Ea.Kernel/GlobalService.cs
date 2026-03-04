using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IGlobalService))]
    sealed class GlobalService : AbstractSingletonMetaModelService<Global>, IGlobalService
    {
    }
}

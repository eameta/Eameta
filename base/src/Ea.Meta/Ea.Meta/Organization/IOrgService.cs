using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOrgService: ISingletonMetaModelService<OrgSpecification>
    {
        /// <summary>
        /// 
        /// </summary>
        IList<string> MemberEntityNames { get; }
    }
}

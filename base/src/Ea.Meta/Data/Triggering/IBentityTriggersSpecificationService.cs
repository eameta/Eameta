using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityTriggersSpecificationService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<BentityTriggersSpecification> ListeningSpecifications { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        BentityTriggersSpecification GetListeningSpecification(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentityTriggersSpecification"></param>
        /// <returns></returns>
        bool TryGetListeningSpecification(string entityName, out BentityTriggersSpecification bentityTriggersSpecification);
    }
}

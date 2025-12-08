using System;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityOperationSpecificationService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<BentityOperationSpecification> Specifications { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentityOperationSpecification"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out BentityOperationSpecification bentityOperationSpecification);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BentityOperation> GetAll(string entityName);
    }
}

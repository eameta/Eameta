using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityValidationService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<BentityValidation> Validations { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BentityValidation> GetValidationsByEntity(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="validation"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out BentityValidation validation);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        BentityValidation Get(Comb id);
    }
}

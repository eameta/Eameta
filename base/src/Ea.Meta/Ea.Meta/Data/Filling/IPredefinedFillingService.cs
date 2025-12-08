using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPredefinedFillingService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<PredefinedFilling> Fillings { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<PredefinedFilling> GetFillingsByEntity(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filling"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out PredefinedFilling filling);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        PredefinedFilling Get(Comb id);
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityIntercomputationService : IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Comb id) where T: AbstractBentityIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="bentityIntercomputation"></param>
        /// <returns></returns>
        bool TryGet<T>(Comb id, out T bentityIntercomputation) where T: AbstractBentityIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        ICollection<AbstractBentityIntercomputation> Intercomputations { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        bool TryGetAll(string entityName, out IList<AbstractBentityIntercomputation> intercomputations);
    }
}

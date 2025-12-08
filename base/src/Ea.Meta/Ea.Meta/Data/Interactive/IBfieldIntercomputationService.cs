using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldIntercomputationService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="bfieldIntercomputation"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        bool TryGet<T>(string entityName, string bfieldName, out T bfieldIntercomputation) where T : BfieldIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        bool TryGetAll(string entityName, out ICollection<BfieldIntercomputation> intercomputations);

        /// <summary>
        /// 
        /// </summary>
        ICollection<BfieldIntercomputation> All { get; }
    }
}

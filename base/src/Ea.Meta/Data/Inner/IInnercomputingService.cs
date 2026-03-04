using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public interface IInnercomputingService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bundle"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out BentityInnercomputingBundle bundle);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<BentityInnercomputingBundle> GetAll();
    }
}

using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityScalarService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        BentityScalar Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BentityScalar> GetAll(string entityName);
    }
}

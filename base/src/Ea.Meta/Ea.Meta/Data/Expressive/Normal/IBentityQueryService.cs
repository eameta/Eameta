using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityQueryService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        BentityQuery Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        QueryItem GetItem(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out BentityQuery bentityQuery);
    }
}

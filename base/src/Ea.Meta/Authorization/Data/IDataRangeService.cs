using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 数据范围服务
    /// </summary>
    public interface IDataRangeService : IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DataRange Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataRange"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out DataRange dataRange);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<DataRange> List(string entityName);
    }
}

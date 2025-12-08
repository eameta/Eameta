using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 预定义数据范围组服务
    /// </summary>
    public interface IPredefinedDataRangesService : IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        PredefinedDataRanges Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="predefinedDataRanges"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out PredefinedDataRanges predefinedDataRanges);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<PredefinedDataRanges> List(string entityName);
    }
}

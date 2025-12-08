using System;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEntityJoinsService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 获取指定名称的实体表
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        EntityJoins Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entityJoins"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out EntityJoins entityJoins);
    }
}

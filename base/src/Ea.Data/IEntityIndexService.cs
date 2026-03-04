using System;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEntityIndexService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        IList<EntityIndex> GetAllByEntity(string entityName);

        /// <summary>
        /// 获取有索引的表集合
        /// </summary>
        /// <returns></returns>
        ICollection<string> GetEntities();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        EntityIndex Get(Comb id);

        /// <summary>
        /// 是否存在重复
        /// </summary>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        bool IsDuplicate(EntityIndex entityIndex);
    }
}

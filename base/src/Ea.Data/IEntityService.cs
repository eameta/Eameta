using System;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEntityService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 实体表配置器
        /// </summary>
        EntityConfigurator Configurator { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        Entity Get(int sn);

        /// <summary>
        /// 获取指定名称的实体表
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Entity Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out Entity entity);
    }
}

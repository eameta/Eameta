using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 实体标签接口，实体标签代表了一个或多个实体表，用于描述引用多表的目标
    /// </summary>
    /// <remarks>实体标签只能属于默认数据域，所以不声明数据域。</remarks>
    public interface IEntityTag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 父标签
        /// </summary>
        string Parent { get; }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Entity entity);
    }
}

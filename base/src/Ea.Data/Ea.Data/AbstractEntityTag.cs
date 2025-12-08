using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractEntityTag: IEntityTag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IEntityTag.GetDisplayName(IRunningContext runningContext)
        {
            return GetDisplayName(runningContext);
        }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType());
        }

        /// <summary>
        /// 父标签
        /// </summary>
        public virtual string Parent
        {
            get { return null; }
        }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool IEntityTag.IsMatch(IRunningContext runningContext, Entity entity)
        {
            return IsMatch(runningContext, entity);
        }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, Entity entity)
        {
            return true;
        }
    }
}

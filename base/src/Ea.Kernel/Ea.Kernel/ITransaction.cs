using System;
using System.Collections.Generic;

namespace Ea
{
    /// <summary>
    /// 事务处理接口
    /// </summary>
    public interface ITransaction : IDisposable
    {
        /// <summary>
        /// 注册本次事务影响到的缓存标签
        /// </summary>
        /// <param name="tags"></param>
        void DirtyCache( ICollection<string> tags );

        /// <summary>
        /// 提交事务
        /// </summary>
        void Commit();

        /// <summary>
        /// 回滚事务
        /// </summary>
        void Rollback();
    }
}
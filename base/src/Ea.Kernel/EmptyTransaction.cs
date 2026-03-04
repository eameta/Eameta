using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 空事务（用于一些没有必要启用事务的情况，如：只读情况下的数据库存取器）
    /// </summary>
    public sealed class EmptyTransaction : ITransaction
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly EmptyTransaction Instance = new EmptyTransaction();

        /// <summary>
        /// 注册本次事务影响到的所有缓存标签
        /// </summary>
        /// <param name="cacheTags"></param>
        public void DirtyCache( ICollection<string> cacheTags )
        {
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void Commit()
        {
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void Rollback()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
        }
    }
}

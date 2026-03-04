using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 事务型运行上下文
    /// </summary>
    public interface ITransactionalRunningContext: IRunningContext
    {
        /// <summary>
        /// 执行事务
        /// </summary>
        void CommitTransaction();
    }
}

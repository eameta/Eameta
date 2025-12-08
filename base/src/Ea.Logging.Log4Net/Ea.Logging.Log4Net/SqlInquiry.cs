using System;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class SqlInquiry : AbstractInquiry, ISqlInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        protected override AbstractSqliteLogPersistence GetPersistence(IRunningContext runningContext, string backupName)
        {
            return SqliteSqlPersistence.GetInstance(runningContext, backupName);
        }
    }
}
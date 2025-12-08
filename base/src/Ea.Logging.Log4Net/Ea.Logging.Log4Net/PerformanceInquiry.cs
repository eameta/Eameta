using System;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class PerformanceInquiry : AbstractInquiry, IPerformanceInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        protected override AbstractSqliteLogPersistence GetPersistence(IRunningContext runningContext, string backupName)
        {
            return SqlitePerformancePersistence.GetInstance(runningContext, backupName);
        }
    }
}
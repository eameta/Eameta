using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class NullLoggerFactory: ILoggerFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ILogger Create(Type type)
        {
            return NullLogger.Instance;
        }

        /// <summary>
        /// 将缓冲中的日志全部写入
        /// </summary>
        public void FlushBuffers()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetRequestBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetPerformanceBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetSqlBackupFiles()
        {
            return new LogFileInfo[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetDmBackupFiles()
        {
            return new LogFileInfo[0];
        }
    }
}

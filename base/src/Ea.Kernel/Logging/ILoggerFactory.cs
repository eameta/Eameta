using System;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILoggerFactory
    {
        /// <summary>
        /// 创建日志记录器
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        ILogger Create(Type type);

        /// <summary>
        /// 将缓冲中的日志全部写入
        /// </summary>
        void FlushBuffers();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        string Inspect();

        /// <summary>
        /// 获取日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetBackupFiles();

        /// <summary>
        /// 获取请求日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetRequestBackupFiles();

        /// <summary>
        /// 获取性能日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetPerformanceBackupFiles();

        /// <summary>
        /// 获取SQL日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetSqlBackupFiles();

        /// <summary>
        /// 获取数据操纵日志备份名
        /// </summary>
        /// <returns></returns>
        LogFileInfo[] GetDmBackupFiles();
    }
}
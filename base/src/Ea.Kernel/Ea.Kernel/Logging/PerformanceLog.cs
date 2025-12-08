using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PerformanceLog : IDisposable
    {
        ILogger logger;
        bool disposed;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public PerformanceLog(ILogger logger, string comment, params string[] tags)
        {
            this.logger = logger;
            logger.Start(comment, tags);
        }

        #region 释放资源

        /// <summary>
        /// 
        /// </summary>
        void IDisposable.Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        ~PerformanceLog()
        {
            // 析构函数不释放托管资源
            Dispose(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            // 释放托管资源
            if (disposing)
            {
                // 清空所有已执行命令的运行上下文
                logger?.Stop();
                logger = null;
            }

            // 释放非托管资源
            disposed = true;
        }

        #endregion

    }
}

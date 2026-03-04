using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Logging
{
    /// <summary>
    /// 日志文件信息
    /// </summary>
    public sealed class LogFileInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="lastWriteTime"></param>
        /// <param name="size"></param>
        public LogFileInfo(string name, DateTime lastWriteTime, long size)
        {
            Name = name;
            LastWriteTime = lastWriteTime;
            Size = size;
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 最后写入时间
        /// </summary>
        public DateTime LastWriteTime
        {
            get;
        }

        /// <summary>
        /// 文件大小
        /// </summary>
        public long Size
        {
            get;
        }
    }
}

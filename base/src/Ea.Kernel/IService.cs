using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 服务接口
    /// </summary>
    public interface IService
    {
        /// <summary>
        /// 启动时间
        /// </summary>
        DateTime StartAt { get; }

        /// <summary>
        /// 启动错误信息（服务启动过程中错误信息，有启动错误信息时，服务处于警告状态）
        /// </summary>
        string StartingErrMsg { get; }

        /// <summary>
        /// 启动耗时
        /// </summary>
        TimeSpan StartingTimeConsuming { get; }

        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="runningContext"></param>
        void Start( IRunningContext runningContext );

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="runningContext"></param>
        void Stop( IRunningContext runningContext );
    }
}

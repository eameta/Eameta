using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Globalization;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("2cde7403-629d-4f3c-8fc8-e665e22c6dcc")] //0374de2c9d623c4f8fc8e665e22c6dcc
    public enum LogField
    {
        /// <summary>
        /// 摘要
        /// </summary>
        Brief,
        /// <summary>
        /// 细节
        /// </summary>
        Detail,
        /// <summary>
        /// 日期时间
        /// </summary>
        Date,
        /// <summary>
        /// 数据ID
        /// </summary>
        DataId,
        /// <summary>
        /// 数据状态
        /// </summary>
        DataStatus,
        /// <summary>
        /// 表
        /// </summary>
        Entity,
        /// <summary>
        /// 会话ID
        /// </summary>
        IdentityId,
        /// <summary>
        /// IP
        /// </summary>
        IpAddress,
        /// <summary>
        /// HTTP状态码
        /// </summary>
        HttpStatusCode,
        /// <summary>
        /// 级别
        /// </summary>
        Level,
        /// <summary>
        /// 记录者
        /// </summary>
        Logger,
        /// <summary>
        /// 方法
        /// </summary>
        Method,
        /// <summary>
        /// 路径
        /// </summary>
        Path,
        /// <summary>
        /// 性能指标
        /// </summary>
        Performance,
        /// <summary>
        /// 跟踪Id
        /// </summary>
        TraceId,
        /// <summary>
        /// 跨度Id
        /// </summary>
        SpanId,
        /// <summary>
        /// 流水号
        /// </summary>
        RunningNumber,
        /// <summary>
        /// 线程
        /// </summary>
        Thread,
        /// <summary>
        /// 用户标识
        /// </summary>
        UserKey
    }
}

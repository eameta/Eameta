using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net;

/// <summary>
/// 
/// </summary>
public class UrlCheckResult
{
    /// <summary>
    /// 待检测的升级地址
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// 响应状态码（如200、404）
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public long ResponseTimeMs { get; set; }

    /// <summary>
    /// 下载速度（KB/s）
    /// </summary>
    public double DownloadSpeedKbPerSec { get; set; }

    /// <summary>
    /// 错误信息（不可用时返回）
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;
}

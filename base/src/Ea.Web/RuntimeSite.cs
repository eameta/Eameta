namespace Ea.Web;

/// <summary>
/// 运行库站点
/// </summary>
internal sealed class RuntimeSite
{
    /// <summary>
    /// 
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Url
    {
        get;
        set;
    }

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public long ResponseTimeMs { get; set; }

    /// <summary>
    /// 下载速度（KB/s）
    /// </summary>
    public double DownloadSpeedKbPerSec { get; set; }

}

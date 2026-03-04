using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ea.Net;

/// <summary>
/// 
/// </summary>
public interface IUrlCheckHelper
{
    /// <summary>
    /// 批量检测多个地址
    /// </summary>
    /// <param name="urls">待检测的地址列表</param>
    /// <param name="timeoutMs">超时时间（毫秒），默认5000</param>
    /// <param name="maxConcurrency">最大并发数，默认5</param>
    /// <returns>检测结果列表</returns>
    Task<List<UrlCheckResult>> CheckUrlsAsync(List<string> urls, int timeoutMs = 5000, int maxConcurrency = 5);

    /// <summary>
    /// 批量检测一个地址
    /// </summary>
    /// <param name="url">待检测的地址</param>
    /// <param name="timeoutMs">超时时间（毫秒），默认5000</param>
    /// <returns>检测结果</returns>
    Task<UrlCheckResult> CheckUrlAsync(string url, int timeoutMs = 5000);
}

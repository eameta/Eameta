// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Net;

/// <summary>
/// 
/// </summary>
public sealed class UrlCheckHelper: IUrlCheckHelper
{
    private readonly IHttpClientFactory _httpClientFactory;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="httpClientFactory"></param>
    public UrlCheckHelper(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// 批量检测多个地址
    /// </summary>
    public async Task<List<UrlCheckResult>> CheckUrlsAsync(List<string> urls, int timeoutMs = 5000, int maxConcurrency = 5)
    {
        if (urls == null || !urls.Any())
            return new List<UrlCheckResult>();

        // 配置并行选项：控制最大并发数
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = maxConcurrency,
            CancellationToken = CancellationToken.None
        };

        var results = new ConcurrentBag<UrlCheckResult>();

        // 并行检测每个地址
        Parallel.ForEach(urls, parallelOptions, async url =>
        {
            var result = await CheckUrlAsync(url, timeoutMs);
            results.Add(result);
        });

        // 转换为有序列表（与输入URL顺序一致）
        return urls.Select(url => results.First(r => r.Url == url)).ToList();
    }

    /// <summary>
    /// 检测单个地址的核心逻辑
    /// </summary>
    public async Task<UrlCheckResult> CheckUrlAsync(string url, int timeoutMs)
    {
        var result = new UrlCheckResult { Url = url };
        var stopwatch = new Stopwatch();

        try
        {
            // 创建HttpClient（带超时配置）
            using var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromMilliseconds(timeoutMs);
            // 禁用自动重定向（避免耗时，可根据需求调整）
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("UpdateChecker/1.0 (.NET 6)");

            // 第一步：HEAD请求检测可用性+响应时间（轻量，不下载内容）
            stopwatch.Start();
            using var headResponse = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, url));
            stopwatch.Stop();

            result.StatusCode = (int)headResponse.StatusCode;
            result.IsAvailable = headResponse.IsSuccessStatusCode;
            result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;

            if (!result.IsAvailable)
            {
                result.ErrorMessage = $"HTTP状态码异常：{headResponse.StatusCode}";
                return result;
            }

            // 第二步：下载少量数据计算下载速度（避免下载完整大文件）
            var downloadStopwatch = new Stopwatch();
            long downloadedBytes = 0;

            downloadStopwatch.Start();
            // 发起GET请求，仅读取前10240字节（10KB）用于测速
            using var getResponse = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            using var stream = await getResponse.Content.ReadAsStreamAsync();
            var buffer = new byte[1024];
            int bytesRead;
            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0 && downloadedBytes < 20480)
            {
                downloadedBytes += bytesRead;
            }
            downloadStopwatch.Stop();

            // 计算下载速度（KB/s）：字节数/1024 / 耗时（秒）
            if (downloadStopwatch.Elapsed.TotalSeconds > 0)
            {
                double speedKbPerSec = (downloadedBytes / 1024.0) / downloadStopwatch.Elapsed.TotalSeconds;
                result.DownloadSpeedKbPerSec = Math.Round(speedKbPerSec, 2);
            }
        }
        catch (TaskCanceledException)
        {
            // 超时异常
            result.IsAvailable = false;
            result.ErrorMessage = $"请求超时（{timeoutMs}ms）";
        }
        catch (HttpRequestException ex)
        {
            // HTTP请求异常（如无法解析域名、连接拒绝）
            result.IsAvailable = false;
            result.StatusCode = (int)(ex.StatusCode ?? HttpStatusCode.BadRequest);
            result.ErrorMessage = $"请求失败：{ex.Message}";
        }
        catch (Exception ex)
        {
            // 其他异常
            result.IsAvailable = false;
            result.ErrorMessage = $"未知错误：{ex.Message}";
        }

        return result;
    }
}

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

using Ea.Net;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Net;

/// <summary>
/// 
/// </summary>
[ApiController]
[Route("net")]
public class UrlCheckController : ControllerBase
{
    private readonly IUrlCheckHelper _urlCheckHelper;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="urlCheckHelper"></param>
    public UrlCheckController(IUrlCheckHelper urlCheckHelper)
    {
        _urlCheckHelper = urlCheckHelper;
    }

    /// <summary>
    /// 检测多个升级地址的可用性和下载速度
    /// </summary>
    /// <param name="request">包含待检测URL的请求体</param>
    /// <returns>检测结果</returns>
    [HttpPost("checkurl")]
    public async Task<IActionResult> CheckUrls([FromBody] CheckUrlRequest request)
    {
        if (string.IsNullOrEmpty(request.Url))
        {
            return BadRequest("待检测的URL不能为空");
        }

        // 调用检测服务
        var results = await _urlCheckHelper.CheckUrlAsync(request.Url, request.TimeoutMs ?? 5000);

        return Ok(new
        {
            Success = true,
            Data = results
        });
    }

    /// <summary>
    /// 检测多个升级地址的可用性和下载速度
    /// </summary>
    /// <param name="request">包含待检测URL列表的请求体</param>
    /// <returns>检测结果</returns>
    [HttpPost("checkurls")]
    public async Task<IActionResult> CheckUrls([FromBody] CheckUrlsRequest request)
    {
        if (request.Urls == null || !request.Urls.Any())
        {
            return BadRequest("请提供至少一个待检测的URL");
        }

        // 调用检测服务
        var results = await _urlCheckHelper.CheckUrlsAsync(
            request.Urls,
            request.TimeoutMs ?? 5000,
            request.MaxConcurrency ?? 5);

        // 可选：对结果排序（按下载速度降序，响应时间升序）
        var sortedResults = results
            .OrderByDescending(r => r.IsAvailable)
            .ThenByDescending(r => r.DownloadSpeedKbPerSec)
            .ThenBy(r => r.ResponseTimeMs)
            .ToList();

        return Ok(new
        {
            Success = true,
            Data = sortedResults,
            RecommendedUrl = sortedResults.FirstOrDefault(r => r.IsAvailable)?.Url
        });
    }
}

/// <summary>
/// 检测请求参数
/// </summary>
public class CheckUrlRequest
{
    /// <summary>
    /// 待检测的URL
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// 超时时间（毫秒），默认5000
    /// </summary>
    public int? TimeoutMs { get; set; }

    /// <summary>
    /// 最大并发数，默认5
    /// </summary>
    public int? MaxConcurrency { get; set; }
}

/// <summary>
/// 检测请求参数
/// </summary>
public class CheckUrlsRequest
{
    /// <summary>
    /// 待检测的URL列表
    /// </summary>
    public List<string> Urls { get; set; } = new List<string>();

    /// <summary>
    /// 超时时间（毫秒），默认5000
    /// </summary>
    public int? TimeoutMs { get; set; }

    /// <summary>
    /// 最大并发数，默认5
    /// </summary>
    public int? MaxConcurrency { get; set; }
}
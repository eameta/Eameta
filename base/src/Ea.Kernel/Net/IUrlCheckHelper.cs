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

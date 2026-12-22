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
using System.IO;

namespace Ea.FileStoring;

/// <summary>
/// 本地副本读取访问：外部存储尚未完成上传时，读取路径可退回本地暂存副本
/// </summary>
/// <remarks>
/// 外部存储（如 OSS）保存时只登记任务并保留本地暂存副本，上传在提交后异步执行。
/// 上传完成前远端对象并不存在，此时应按本地副本提供读取，而不是生成远端地址导致 404。
/// </remarks>
public interface IFileLocalStreamAccess
{
    /// <summary>
    /// 尝试获取本地副本的读取流；本地没有副本时返回假（不抛异常）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="fileIndexId"></param>
    /// <param name="stream"></param>
    /// <returns></returns>
    bool TryGetLocalReadStream(IRunningContext runningContext, Comb fileIndexId, out Stream stream);
}

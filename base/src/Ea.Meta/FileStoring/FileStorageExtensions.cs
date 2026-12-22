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

namespace Ea.FileStoring;

/// <summary>
/// 文件存储扩展
/// </summary>
public static class FileStorageExtensions
{
    /// <summary>
    /// 是否应退回本地副本读取：外部存储尚未完成上传（远端对象还不存在），但本地副本存在
    /// </summary>
    /// <param name="fileStorage"></param>
    /// <param name="runningContext"></param>
    /// <param name="fileIndexId"></param>
    /// <returns></returns>
    public static bool ShouldUseLocalCopy(this IFileStorage fileStorage, IRunningContext runningContext, Comb fileIndexId)
    {
        ArgumentValidation.CheckNull(nameof(fileStorage), fileStorage);

        return fileStorage is IFileLocalStreamAccess
            && !fileIndexId.IsEmpty
            && !fileStorage.IsExists(runningContext, fileIndexId)
            && fileStorage.IsExistsLocal(runningContext, fileIndexId);
    }
}

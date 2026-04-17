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

using Ea.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Ea.UI;

/// <summary>
/// 缩略图管理器
/// </summary>
public sealed class ThumbManager
{
    private readonly DirectoryInfo rootDirInfo;
    private readonly ConcurrentDictionary<string, DirectoryInfo> directoryCache = new ConcurrentDictionary<string, DirectoryInfo>();

    /// <summary>
    /// 缩略图管理器
    /// </summary>
    /// <param name="rootPath"></param>
    internal ThumbManager(string rootPath)
    {
        rootDirInfo = new DirectoryInfo(rootPath);
    }

    /// <summary>
    /// 确保获取缩略图
    /// </summary>
    /// <param name="hash"></param>
    /// <param name="extension"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="getOriginal"></param>
    /// <returns></returns>
    public string EnsureGetThumb(string hash, string extension, int width, int height, Func<byte[]> getOriginal)
    {
        ArgumentValidation.CheckEmpty(nameof(hash), hash);
        ArgumentValidation.CheckEmpty(nameof(extension), extension);
        ArgumentValidation.CheckNull(nameof(getOriginal), getOriginal);

        string dirName = hash[..2];
        DirectoryInfo dirInfo = directoryCache.GetOrAdd(dirName, dn =>
        {
            DirectoryInfo info = new DirectoryInfo(Path.Combine(rootDirInfo.FullName, dn));
            if (!info.Exists)
            {
                info.Create();
            }
            return info;
        });

        string filePath = Path.Combine(dirInfo.FullName, $"{hash}-{width}_{height}.webp");
        if (!File.Exists(filePath))
        {
            byte[] original = getOriginal();
            if (ImageUtil.ThumbWebp(original, width, height, out byte[] scaled, out _, out _))
            {
                File.WriteAllBytes(filePath, scaled);
            }
            else
            {
                File.WriteAllBytes(filePath, original);
            }
        }
        return filePath;
    }

    /// <summary>
    /// 确保获取缩略图
    /// </summary>
    /// <param name="hash"></param>
    /// <param name="extension"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="getOriginal"></param>
    /// <returns></returns>
    public async Task<string> EnsureGetThumbAsync(string hash, string extension, int width, int height, Func<byte[]> getOriginal)
    {
        ArgumentValidation.CheckEmpty(nameof(hash), hash);
        ArgumentValidation.CheckEmpty(nameof(extension), extension);
        ArgumentValidation.CheckNull(nameof(getOriginal), getOriginal);

        string dirName = hash[..2];
        DirectoryInfo dirInfo = directoryCache.GetOrAdd(dirName, dn =>
        {
            DirectoryInfo info = new DirectoryInfo(Path.Combine(rootDirInfo.FullName, dn));
            if (!info.Exists)
            {
                info.Create();
            }
            return info;
        });

        string filePath = Path.Combine(dirInfo.FullName, $"{hash}-{width}_{height}.webp");
        if (!File.Exists(filePath))
        {
            byte[] original = getOriginal();
            if (ImageUtil.ThumbWebp(original, width, height, out byte[] scaled, out _, out _))
            {
                await File.WriteAllBytesAsync(filePath, scaled);
            }
            else
            {
                await File.WriteAllBytesAsync(filePath, original);
            }
        }
        return filePath;
    }

}

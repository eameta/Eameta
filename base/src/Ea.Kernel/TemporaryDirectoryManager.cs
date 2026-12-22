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

namespace Ea
{
    /// <summary>
    /// 临时目录管理器，提供定期清理功能
    /// </summary>
    public sealed class TemporaryDirectoryManager
    {
        private readonly DirectoryInfo rootDirInfo;
        private readonly ConcurrentDictionary<string, DirectoryInfo> directoryCache = new ConcurrentDictionary<string, DirectoryInfo>();

        /// <summary>
        /// 临时目录管理器，提供定期清理功能
        /// </summary>
        /// <param name="rootPath"></param>
        internal TemporaryDirectoryManager(string rootPath)
        {
            rootDirInfo = new DirectoryInfo(rootPath);
        }

        /// <summary>
        /// 创建新标识，可作为文件标识或文件夹标识
        /// </summary>
        /// <returns></returns>
        public Comb NewId()
        {
            return Comb.NewComb();
        }

        /// <summary>
        /// 获取目录路径（不创建目录）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDirectoryPath(Comb id)
        {
            DateTime dateTime = id.GetUtcDateTime();
            return Path.Combine(GetHourDir(dateTime), string.Concat(dateTime.ToString("mmss-"), id));
        }

        /// <summary>
        /// 临时目录根路径
        /// </summary>
        public string RootPath
        {
            get { return rootDirInfo.FullName; }
        }

        /// <summary>
        /// 枚举临时目录下的时段目录
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DirectoryInfo> GetHourDirectories()
        {
            if (!rootDirInfo.Exists)
            {
                yield break;
            }

            foreach (DirectoryInfo directory in rootDirInfo.GetDirectories())
            {
                yield return directory;
            }
        }

        /// <summary>
        /// 判断路径是否位于临时目录根下（不含根目录本身）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool IsUnderRoot(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string fullPath = Path.GetFullPath(path);
            string rootPrefix = rootDirInfo.FullName.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return fullPath.StartsWith(rootPrefix, comparison);
        }

        /// <summary>
        /// 删除临时目录根下的文件（越界路径直接忽略）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool TryDeleteFile(string path)
        {
            if (!IsUnderRoot(path))
            {
                return false;
            }

            if (File.Exists(path))
            {
                File.Delete(path);
            }
            return true;
        }

        /// <summary>
        /// 删除临时目录根下的目录（越界路径直接忽略）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool TryDeleteDirectory(string path)
        {
            if (!IsUnderRoot(path))
            {
                return false;
            }

            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            return true;
        }

        /// <summary>
        /// 创建目录，并返回目录路径
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string NewDirectoryPath(Comb id)
        {
            DateTime dateTime = id.GetUtcDateTime();
            string directoryFullName = Path.Combine(EnsureHourDir(dateTime).FullName, string.Concat(dateTime.ToString("mmss-"), id));
            if (!Directory.Exists(directoryFullName))
            {
                Directory.CreateDirectory(directoryFullName);
            }
            return directoryFullName;
        }

        /// <summary>
        /// 获取文件路径（不创建文件）
        /// </summary>
        /// <returns></returns>
        public string GetFilePath()
        {
            return GetFilePath(Comb.NewComb());
        }

        /// <summary>
        /// 获取文件路径（不创建文件）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetFilePath(Comb id)
        {
            DateTime dateTime = id.GetUtcDateTime();
            return Path.Combine(EnsureHourDir(dateTime).FullName, string.Concat(dateTime.ToString("mmss-"), id, ".temp"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private string GetHourDir(DateTime dateTime)
        {
            string hourDirName = GetHourDirName(dateTime);
            return Path.Combine(rootDirInfo.FullName, hourDirName);
        }

        /// <summary>
        /// 确保时段子目录已创建，并返回该目录信息
        /// </summary>
        /// <returns></returns>
        private DirectoryInfo EnsureHourDir(DateTime dateTime)
        {
            string hourDirName = GetHourDirName(dateTime);
            string cacheKey = Path.Combine(rootDirInfo.FullName, hourDirName);

            if (directoryCache.TryGetValue(cacheKey, out DirectoryInfo cachedDir) && cachedDir.Exists)
            {
                return cachedDir;
            }

            // 缓存不存在或目录不存在，使用 GetOrAdd
            return directoryCache.GetOrAdd(cacheKey, key =>
            {
                // 再次检查，因为可能在进入 GetOrAdd 之前目录已经被其他线程创建
                DirectoryInfo[] subdirectories = rootDirInfo.GetDirectories(hourDirName, SearchOption.TopDirectoryOnly);
                if (subdirectories.Length > 0)
                {
                    return subdirectories[0];
                }
                return rootDirInfo.CreateSubdirectory(hourDirName);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static string GetHourDirName(DateTime dateTime)
        {
            return dateTime.ToString("yyyyMMdd-HH");
        }
    }
}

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
        /// 获取目录路径
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDirectoryPath(Comb id)
        {
            DateTime dateTime = id.GetDateTime();
            return Path.Combine(GetHourDir(dateTime), string.Concat(dateTime.ToString("mmss-"), id));
        }

        /// <summary>
        /// 创建目录，并返回目录路径
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string NewDirectoryPath(Comb id)
        {
            DateTime dateTime = id.GetDateTime();
            string directoryFullName = Path.Combine(EnsureHourDir(dateTime).FullName, string.Concat(dateTime.ToString("mmss-"), id));
            if (!Directory.Exists(directoryFullName))
            {
                Directory.CreateDirectory(directoryFullName);
            }
            return directoryFullName;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetFilePath()
        {
            return GetFilePath(Comb.NewComb());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetFilePath(Comb id)
        {
            DateTime dateTime = id.GetDateTime();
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

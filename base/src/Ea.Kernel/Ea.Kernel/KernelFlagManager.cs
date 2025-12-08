using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;

namespace Ea
{
    /// <summary>
    /// 内核标签管理器（线程安全版本）
    /// </summary>
    public sealed class KernelFlagManager : IDisposable
    {
        private readonly KernelProperties properties;
        private readonly Lazy<string> flagsRootDirectory;
        private readonly ConcurrentDictionary<string, Lazy<string>> directoryCache = new ConcurrentDictionary<string, Lazy<string>>(StringComparer.OrdinalIgnoreCase);
        private bool disposed = false;

        /// <summary>
        /// 内核标签管理器
        /// </summary>
        /// <param name="properties">内核属性配置</param>
        internal KernelFlagManager(KernelProperties properties)
        {
            this.properties = properties ?? throw new ArgumentNullException(nameof(properties));

            // 使用Lazy线程安全初始化根目录
            flagsRootDirectory = new Lazy<string>(() =>
            {
                string path = Path.Combine(this.properties.EraConfigLogsDirectory, "flags");
                Directory.CreateDirectory(path); // CreateDirectory是幂等的
                return path;
            }, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>
        /// 获取标志文件的完整路径
        /// </summary>
        private string GetFilePath(string[] keys)
        {
            if (keys == null || keys.Length == 0)
                throw new ArgumentException("键值不能为空", nameof(keys));

            return Path.Combine(flagsRootDirectory.Value, string.Join(Path.DirectorySeparatorChar, keys) + ".flag");
        }

        /// <summary>
        /// 获取或创建目录（线程安全）
        /// </summary>
        private string GetOrCreateDirectory(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return flagsRootDirectory.Value;

            // 使用ConcurrentDictionary + Lazy实现无锁目录创建
            var lazyDirectory = directoryCache.GetOrAdd(relativePath, key =>
                new Lazy<string>(() =>
                {
                    string fullPath = Path.Combine(flagsRootDirectory.Value, key);
                    Directory.CreateDirectory(fullPath); // 幂等操作
                    return fullPath;
                }, LazyThreadSafetyMode.ExecutionAndPublication)
            );

            return lazyDirectory.Value;
        }

        /// <summary>
        /// 构建完整路径并确保目录存在
        /// </summary>
        private string BuildFullPath(string[] keys)
        {
            if (keys == null || keys.Length == 0)
                throw new ArgumentException("键值不能为空", nameof(keys));

            // 获取父目录路径
            string parentRelativePath = keys.Length > 1 ?
                string.Join(Path.DirectorySeparatorChar, keys, 0, keys.Length - 1) :
                string.Empty;

            // 确保目录存在
            GetOrCreateDirectory(parentRelativePath);

            return GetFilePath(keys);
        }

        /// <summary>
        /// 获取标志内容
        /// </summary>
        /// <param name="keys">路径键值</param>
        /// <returns>标志内容，不存在时返回null</returns>
        public string Get(params string[] keys)
        {
            if (disposed) throw new ObjectDisposedException(nameof(KernelFlagManager));
            if (keys == null || keys.Length == 0)
                throw new ArgumentException("路径不能为空", nameof(keys));

            string filePath = GetFilePath(keys);
            try
            {
                return File.Exists(filePath) ? File.ReadAllText(filePath) : null;
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"读取标志文件失败: {filePath}", ex);
            }
        }

        /// <summary>
        /// 设置标志内容
        /// </summary>
        /// <param name="content">内容</param>
        /// <param name="keys">路径键值</param>
        public void Set(string content, params string[] keys)
        {
            if (disposed) throw new ObjectDisposedException(nameof(KernelFlagManager));
            if (content == null)
                throw new ArgumentNullException(nameof(content));
            if (keys == null || keys.Length == 0)
                throw new ArgumentException("路径不能为空", nameof(keys));

            string filePath = BuildFullPath(keys);
            try
            {
                // 原子写入：先写入临时文件，然后移动替换
                string tempPath = Path.ChangeExtension(filePath, ".tmp");
                File.WriteAllText(tempPath, content);
                File.Move(tempPath, filePath, true);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"写入标志文件失败: {filePath}", ex);
            }
        }

        /// <summary>
        /// 删除标志或目录
        /// </summary>
        /// <param name="keys">路径键值</param>
        /// <param name="recursive">是否递归删除</param>
        public void Delete(string[] keys, bool recursive = false)
        {
            if (disposed) throw new ObjectDisposedException(nameof(KernelFlagManager));
            if (keys == null || keys.Length == 0)
                throw new ArgumentException("路径不能为空", nameof(keys));

            // 删除文件
            string filePath = GetFilePath(keys);
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"删除文件失败: {filePath}", ex);
            }

            // 删除目录（如果允许递归）
            if (recursive)
            {
                string directoryPath = Path.Combine(flagsRootDirectory.Value, string.Join(Path.DirectorySeparatorChar, keys));
                try
                {
                    if (Directory.Exists(directoryPath))
                        Directory.Delete(directoryPath, true);
                }
                catch (IOException ex)
                {
                    throw new InvalidOperationException($"删除目录失败: {directoryPath}", ex);
                }
            }
        }

        /// <summary>
        /// 删除整个标志根目录
        /// </summary>
        public void DeleteRoot()
        {
            if (disposed) throw new ObjectDisposedException(nameof(KernelFlagManager));

            try
            {
                string directoryPath = flagsRootDirectory.Value;
                if (Directory.Exists(directoryPath))
                {
                    Directory.Delete(directoryPath, true);
                }
                // 清空缓存
                directoryCache.Clear();
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"删除根目录失败", ex);
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!disposed)
            {
                disposed = true;
                directoryCache.Clear();
            }
        }
    }
}
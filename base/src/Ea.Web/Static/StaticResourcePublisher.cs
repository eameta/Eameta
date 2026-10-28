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
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Static
{
    /// <summary>
    /// 平台生成型静态资源（合并样式、脚本）的发布器。
    /// <para>
    /// 非调试模式（<see cref="WebConfigurationSection.DebugResource"/> 为 false）下，页面第一次引入某个
    /// 资源时，把它的内容写入 wwwroot/ea 目录（文件名含内容 Hash），并同时写出 Brotli、Gzip 预压缩文件，
    /// 供前置服务器（如 nginx 的 gzip_static、brotli_static）或 CDN 直接使用；之后页面直接引用该静态
    /// 文件，不必每个请求都重新合并内容。
    /// </para>
    /// <para>
    /// 调试模式、开关关闭（<see cref="WebConfigurationSection.StaticResource"/> 为 false）、写盘失败
    /// （如应用池没有 wwwroot 的写权限）时返回空引用，由调用方回退到原来的动态请求地址。
    /// </para>
    /// </summary>
    internal static class StaticResourcePublisher
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 静态资源目录名称（位于 wwwroot 下）
        /// </summary>
        internal const string DIRECTORY_NAME = "ea";

        /// <summary>
        /// Brotli 预压缩文件的扩展名
        /// </summary>
        internal const string EXTENSION_BROTLI = ".br";

        /// <summary>
        /// Gzip 预压缩文件的扩展名
        /// </summary>
        internal const string EXTENSION_GZIP = ".gz";

        /// <summary>
        /// 已确认发布的文件名（本进程内）及其确认时间。
        /// <para>
        /// 避免每次渲染都访问文件系统；同时保留重新校验的间隔，文件被外部（如运维手工清理）删除后能自动重建。
        /// </para>
        /// </summary>
        private static readonly ConcurrentDictionary<string, DateTime> published = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 已发布文件的重新校验间隔
        /// </summary>
        private static readonly TimeSpan revalidateInterval = TimeSpan.FromMinutes(5);

        /// <summary>
        /// 写盘临界区（生成内容与写文件串行，避免并发重复生成）
        /// </summary>
        private static readonly object syncRoot = new object();

        /// <summary>
        /// 是否已记录过写盘失败
        /// </summary>
        private static int failureLogged;

        /// <summary>
        /// wwwroot 的物理目录（由 Startup 注入，与静态文件中间件的 FileProvider 同源）
        /// </summary>
        internal static string RootDirectory { get; set; }

        /// <summary>
        /// 发布资源并返回其静态文件地址（内容为文本，按 UTF-8 无 BOM 写出）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="name">资源逻辑名（如 GetGlobalCss），只用字母、数字、短横线、下划线和点</param>
        /// <param name="extension">扩展名（不含点，如 css、js）</param>
        /// <param name="hash">内容 Hash（由平台按配置、元数据、语言等派生）</param>
        /// <param name="contentFactory">内容生成方法，仅在确实需要写入文件时调用</param>
        /// <returns>静态文件的地址；不可发布（调试模式、开关关闭、写盘失败）时返回空引用</returns>
        internal static string TryPublish(IRunningContext runningContext, HttpRequest httpRequest, string name, string extension, string hash, Func<string> contentFactory)
        {
            if (contentFactory == null)
            {
                return null;
            }

            return TryPublish(runningContext, httpRequest, name, extension, hash, () => Encoding.UTF8.GetBytes(contentFactory() ?? string.Empty));
        }

        /// <summary>
        /// 发布资源并返回其静态文件地址。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="name">资源逻辑名（如 GetGlobalCss），只用字母、数字、短横线、下划线和点</param>
        /// <param name="extension">扩展名（不含点，如 css、js）</param>
        /// <param name="hash">内容 Hash（由平台按配置、元数据、语言等派生）</param>
        /// <param name="contentFactory">内容生成方法，仅在确实需要写入文件时调用</param>
        /// <returns>静态文件的地址；不可发布（调试模式、开关关闭、写盘失败）时返回空引用</returns>
        internal static string TryPublish(IRunningContext runningContext, HttpRequest httpRequest, string name, string extension, string hash, Func<byte[]> contentFactory)
        {
            if (runningContext == null || httpRequest == null || contentFactory == null)
            {
                return null;
            }

            ArgumentValidation.CheckEmpty(nameof(name), name);
            ArgumentValidation.CheckEmpty(nameof(extension), extension);

            string rootDirectory = RootDirectory;
            if (string.IsNullOrEmpty(rootDirectory))
            {
                return null;
            }

            // 调试模式与关闭开关时，沿用原来的动态请求
            WebConfigurationSection configuration = WebConfigurationSection.GetCurrent();
            if (configuration.DebugResource || !configuration.StaticResource)
            {
                return null;
            }

            string pathBase = httpRequest.PathBase;
            string fileName = BuildFileName(name, extension, hash, pathBase);
            string url = string.Concat(pathBase, "/", DIRECTORY_NAME, "/", fileName);

            DateTime confirmedAt;
            if (published.TryGetValue(fileName, out confirmedAt) && (DateTime.UtcNow - confirmedAt) < revalidateInterval)
            {
                return url;
            }

            try
            {
                lock (syncRoot)
                {
                    if (published.TryGetValue(fileName, out confirmedAt) && (DateTime.UtcNow - confirmedAt) < revalidateInterval)
                    {
                        return url;
                    }

                    string directory = Path.Combine(rootDirectory, DIRECTORY_NAME);
                    if (!EnsureFiles(directory, Path.Combine(directory, fileName), contentFactory))
                    {
                        return null;
                    }

                    published[fileName] = DateTime.UtcNow;
                    Logger.DebugFormat("Publish static resource \"{0}\".", fileName);
                }
            }
            catch (Exception ex)
            {
                LogFailure(ex);
                return null;
            }

            return url;
        }

        /// <summary>
        /// 计算文件名：{name}.{hash}{pathBaseToken}.{extension}
        /// <para>
        /// 资源内容里的绝对地址依赖请求的 PathBase，故把 PathBase 也并入文件名，避免同一个 wwwroot 上
        /// 不同挂载路径的资源互相覆盖。
        /// </para>
        /// </summary>
        /// <param name="name"></param>
        /// <param name="extension"></param>
        /// <param name="hash"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        private static string BuildFileName(string name, string extension, string hash, string pathBase)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(Sanitize(name));
            builder.Append('.').Append(Sanitize(hash));
            if (!string.IsNullOrEmpty(pathBase))
            {
                builder.Append(".p").Append(ShortHash(pathBase));
            }
            return builder.Append('.').Append(Sanitize(extension)).ToString();
        }

        /// <summary>
        /// 把标识转成安全的文件名片段：只允许字母、数字、短横线、下划线和点，
        /// 含其它字符（含目录穿越的 ..）时改用其 Hash
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private static string Sanitize(string token)
        {
            if (string.IsNullOrEmpty(token) || token.IndexOf("..", StringComparison.Ordinal) >= 0)
            {
                return ShortHash(token ?? string.Empty);
            }

            foreach (char c in token)
            {
                if (!IsSafeFileNameChar(c))
                {
                    return ShortHash(token);
                }
            }
            return token;
        }

        /// <summary>
        /// 是否为安全的文件名片段字符
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        private static bool IsSafeFileNameChar(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.';
        }

        /// <summary>
        /// 取内容 Hash 的前 8 位
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        private static string ShortHash(string content)
        {
            string hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, content);
            return hash.Substring(0, Math.Min(8, hash.Length));
        }

        /// <summary>
        /// 确保主体文件与预压缩文件都存在
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="filePath"></param>
        /// <param name="contentFactory"></param>
        /// <returns></returns>
        private static bool EnsureFiles(string directory, string filePath, Func<byte[]> contentFactory)
        {
            string brotliPath = filePath + EXTENSION_BROTLI;
            string gzipPath = filePath + EXTENSION_GZIP;
            if (File.Exists(filePath) && File.Exists(brotliPath) && File.Exists(gzipPath))
            {
                return true;
            }

            Directory.CreateDirectory(directory);

            // 内容只在确实需要写入时才生成（且三个文件共用同一份内容）
            byte[] content = null;
            foreach (string path in new[] { filePath, brotliPath, gzipPath })
            {
                if (File.Exists(path))
                {
                    continue;
                }

                if (content == null)
                {
                    content = contentFactory() ?? Array.Empty<byte>();
                }

                WriteFile(directory, path, string.Equals(path, filePath, StringComparison.Ordinal) ? content : Compress(path, content));
            }

            return true;
        }

        /// <summary>
        /// 压缩内容（按文件扩展名决定压缩方式）
        /// </summary>
        /// <param name="path"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] Compress(string path, byte[] content)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                using (Stream stream = path.EndsWith(EXTENSION_BROTLI, StringComparison.OrdinalIgnoreCase)
                                            ? new BrotliStream(memory, CompressionLevel.Optimal, true)
                                            : new GZipStream(memory, CompressionLevel.Optimal, true))
                {
                    stream.Write(content, 0, content.Length);
                }
                return memory.ToArray();
            }
        }

        /// <summary>
        /// 先写临时文件再原子替换，避免并发的读者读到写了一半的文件
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="path"></param>
        /// <param name="data"></param>
        private static void WriteFile(string directory, string path, byte[] data)
        {
            string tempPath = Path.Combine(directory, string.Concat(Path.GetFileName(path), ".", Guid.NewGuid().ToString("N"), ".tmp"));
            try
            {
                using (FileStream stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(data, 0, data.Length);
                    stream.Flush(true);
                }
                File.Move(tempPath, path, true);
            }
            catch
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch
                {
                    // 忽略临时文件的清理失败
                }
                throw;
            }
        }

        /// <summary>
        /// 写盘失败只记录一次（页面已回退到动态请求，功能不受影响）
        /// </summary>
        /// <param name="exception"></param>
        private static void LogFailure(Exception exception)
        {
            if (Interlocked.Exchange(ref failureLogged, 1) == 0)
            {
                Logger.Warn($"Fail to publish static resource, fallback to dynamic request. Directory = {RootDirectory}.", exception);
            }
        }
    }
}

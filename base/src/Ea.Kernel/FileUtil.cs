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
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Ea.Security;

namespace Ea
{
    /// <summary>
    /// 文件工具类
    /// </summary>
    public static class FileUtil
    {
        private static readonly string[] WEB_IMAGE_EXTENSIONS = ".png,.gif,.jpg,.jpeg,.svg,.webp,.avif".Split(',');

        #region 采用Mutex互斥方式操作文件

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private static string GetMutexName(string filePath)
        {
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, filePath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="content"></param>
        /// <param name="encoding"></param>
        public static void MutexWrite(string filePath, string content, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(encoding), encoding);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    File.WriteAllText(filePath, content, encoding);
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        public static void MutexDelete(string filePath)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    File.Delete(filePath);
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string MutexReadString(string filePath, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(encoding), encoding);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    return File.Exists(filePath) ? File.ReadAllText(filePath, encoding) : null;
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="mode"></param>
        /// <param name="access"></param>
        /// <param name="share"></param>
        /// <param name="handler"></param>
        public static void MutexOpen(string filePath, FileMode mode, FileAccess access, FileShare share, Action<FileStream> handler)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    using (FileStream fileStream = File.Open(filePath, mode, access, share))
                    {
                        handler(fileStream);
                    }
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="handler"></param>
        public static void Mutex(string filePath, Action handler)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    handler();
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="content"></param>
        /// <param name="timeoutMs"></param>
        /// <returns></returns>
        public static bool MutexCompareAndWrite(string filePath, string content, int timeoutMs = 5000)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckRange(nameof(timeoutMs), timeoutMs, 1, int.MaxValue);

            string mutexName = GetMutexName(filePath);
            Mutex mutex = null;
            bool hasMutex = false; // 是否成功获取锁

            try
            {
                mutex = new Mutex(false, mutexName);

                try
                {
                    hasMutex = mutex.WaitOne(timeoutMs, false);
                }
                catch (AbandonedMutexException)
                {
                    // 捕获被遗弃的锁（前一个线程异常退出），仍视为获取锁成功
                    hasMutex = true;
                }

                if (!hasMutex)
                {
                    throw new TimeoutException($"获取文件[{filePath}]的互斥锁超时（{timeoutMs}ms）");
                }

                // 对比内容并写入
                bool contentIsSame = false;
                if (File.Exists(filePath))
                {
                    // 读取文件内容
                    string existingContent = File.ReadAllText(filePath, Encoding.UTF8);
                    contentIsSame = string.Equals(existingContent, content, StringComparison.Ordinal);
                }

                // 内容相同则返回false，否则写入
                if (contentIsSame)
                {
                    return false;
                }

                // 确保文件目录存在
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // 写入文件（使用WriteAllText，自动处理文件创建/覆盖）
                File.WriteAllText(filePath, content, Encoding.UTF8);
                return true;
            }
            finally
            {
                // 仅当成功获取锁时，才释放锁
                if (mutex != null && hasMutex)
                {
                    try
                    {
                        mutex.ReleaseMutex();
                    }
                    catch (ApplicationException)
                    {
                        // 忽略“未拥有锁”的异常（理论上不会走到这里，兜底）
                    }
                }
                // 释放Mutex资源
                mutex?.Dispose();
            }
        }

        #endregion

        #region 安全方式读取文件，避免独占锁定

        /// <summary>
        /// 安全方式读取文件，避免独占锁定
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string ReadAllTextWithSafeMode(string filePath)
        {
            ArgumentValidation.CheckEmpty(nameof(filePath), filePath);
            return ReadAllTextWithSafeModeImpl(filePath, Encoding.UTF8);
        }

        /// <summary>
        /// 安全方式读取文件，避免独占锁定
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string ReadAllTextWithSafeMode(string filePath, Encoding encoding)
        {
            ArgumentValidation.CheckEmpty(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(encoding), encoding);
            return ReadAllTextWithSafeModeImpl(filePath, encoding);
        }

        /// <summary>
        /// 安全方式读取文件，避免独占锁定
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        private static string ReadAllTextWithSafeModeImpl(string filePath, Encoding encoding)
        {
            // FileShare.ReadWrite 允许其他进程读写，避免独占锁定
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read,
                // 放开共享权限，避免被其他进程锁定阻塞
                FileShare.ReadWrite,
                // 分块读取缓冲区
                4096,
                // 异步+顺序扫描，优化性能
                FileOptions.SequentialScan | FileOptions.Asynchronous))
            using (var streamReader = new StreamReader(fileStream, encoding))
            {
                // 分块读取，缩短文件锁定时间
                return streamReader.ReadToEnd();
            }
        }

        #endregion

        /// <summary>
        /// 获取整洁的文件扩展名（包括去掉文件扩展名前后空格，转换为小写等等）
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static string GetNeatExtension(string extension)
        {
            if (string.IsNullOrEmpty(extension))
            {
                return extension;
            }
            return extension.Trim().ToLowerInvariant();
        }

        /// <summary>
        /// 根据无扩展名的文件名和扩展名（含句点）组合成文件名
        /// </summary>
        /// <param name="fileNameWithoutExtension"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static string BuildFileName(string fileNameWithoutExtension, string extension)
        {
            if (string.IsNullOrEmpty(fileNameWithoutExtension) || string.IsNullOrEmpty(extension))
            {
                return fileNameWithoutExtension;
            }
            return String.Concat(fileNameWithoutExtension, extension);
        }

        /// <summary>
        /// 指定扩展名文件是否为Web支持的图片
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static bool IsWebImage(string extension)
        {
            if (String.IsNullOrEmpty(extension))
            {
                return false;
            }

            for(int i = 0; i < WEB_IMAGE_EXTENSIONS.Length; i++)
            {
                if (WEB_IMAGE_EXTENSIONS[i].Equals(extension, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

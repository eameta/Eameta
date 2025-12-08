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
            return HashUtil.Compute(filePath, HashType.Sha1, BinaryFormatType.ZBase32);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="content"></param>
        public static void MutexWrite(string filePath, string content)
        {
            MutexWrite(filePath, content, Encoding.UTF8);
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
        /// <returns></returns>
        public static string MutexReadString(string filePath)
        {
            return MutexReadString(filePath, Encoding.UTF8);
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
        /// <returns></returns>
        public static bool MutexCompareAndWrite(string filePath, string content)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(content), content);

            string mutexName = GetMutexName(filePath);
            using (Mutex mutex = new Mutex(false, mutexName))
            {
                mutex.WaitOne();
                try
                {
                    if (File.Exists(filePath) && (File.ReadAllText(filePath) == content))
                    {
                        return false;
                    }

                    File.WriteAllText(filePath, content);
                    return true;
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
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

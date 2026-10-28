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
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Ea.Properties;
using Ea.Text;
using ProtoBuf;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class Util
    {
        /// <summary>
        /// 任意对象值
        /// </summary>
        public static readonly object AnyObject = new object();
        /// <summary>
        /// 
        /// </summary>
        internal static readonly Type GuidAttributeType = typeof(GuidAttribute);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string GetOsInfo()
        {
            try
            {
                if (Environment.OSVersion.Platform == PlatformID.Unix)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo("uname", "-a")
                    {
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process process = new Process { StartInfo = startInfo })
                    {
                        process.Start();
                        return process.StandardOutput.ReadToEnd();
                    }
                }
            }
            catch
            {
                // 忽略错误
            }

            return Environment.OSVersion.ToString();
        }

        /// <summary>
        /// 交换两值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        public static void Exchange<T>(ref T value1, ref T value2)
        {
            T temporay = value1;
            value1 = value2;
            value2 = temporay;
        }

        #region 特征

        /// <summary>
        /// 从类型中获取指定的唯一特征，找不到时返回空，找到多个时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static T GetSingleAttribute<T>(Type type, bool inherit) where T : Attribute
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            object[] attrs = type.GetCustomAttributes(typeof (T), inherit);
            if (attrs.Length == 1)
            {
                return (T) attrs[0];
            }

            if (attrs.Length > 1)
            {
                throw new EaException(String.Format("类型{0}含有多个{1}特征。", type, typeof (T)));
            }

            return default(T);
        }


        /// <summary>
        /// 类型中是否含有指定的一特征，找不到时返回空，找到多个时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static bool ContainsAttribute<T>(Type type, bool inherit) where T : Attribute
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            object[] attrs = type.GetCustomAttributes(typeof(T), inherit);
            return attrs.Length > 0;
        }

        /// <summary>
        /// 从类型中获取指定的唯一特征，找不到时返回空，找到多个时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static T[] GetAttributes<T>(Type type, bool inherit) where T : Attribute
        {
            ArgumentNullException.ThrowIfNull(type);
            object[] attrs = type.GetCustomAttributes(typeof(T), inherit);
            return Array.ConvertAll<object, T>(attrs, obj => (T)obj);
        }

        #endregion

        /// <summary>
        /// 确保指定目录已生成
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="clean">是否清空目录下的内容</param>
        public static void EnsureDirectory(string directoryPath, bool clean = false)
        {
            ArgumentValidation.CheckNull(nameof(directoryPath), directoryPath);

            if (Directory.Exists(directoryPath))
            {
                if (clean)
                {
                    Directory.Delete(directoryPath, true);
                    Directory.CreateDirectory(directoryPath);
                }
            }
            else
            {
                Directory.CreateDirectory(directoryPath);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static string ToString<T>(IEnumerable<T> enumerable)
        {
            if (enumerable == null)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach (T item in enumerable)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(",");
                }

                if (!Equals(item, default(T)))
                {
                    builder.Append(item.ToString());
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 空值安全的ToString
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string NullSafeToString(object value)
        {
            return value == null ? null : value.ToString();
        }

        #region 日志

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="dateTime"></param>
        public static void Log(StreamWriter logger, DateTime dateTime)
        {
            ArgumentValidation.CheckNull(nameof(logger), logger);
            logger.WriteLine(dateTime.ToString("yyyy-MM-dd HH:mm:ss,fff"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="ex"></param>
        public static void Log(StreamWriter logger, Exception ex)
        {
            ArgumentValidation.CheckNull(nameof(logger), logger);
            logger.WriteLine(EaException.MessageAndStack(ex));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stackTrace"></param>
        /// <param name="prefix"></param>
        /// <param name="showHead"></param>
        /// <returns></returns>
        public static string Log(StackTrace stackTrace, string prefix, bool showHead)
        {
            StringWriter writer = new StringWriter();
            Log(writer, stackTrace, prefix, showHead);
            return writer.ToString();
        }

        /// <summary>
        /// 将调用栈记入日志
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="stackTrace"></param>
        /// <param name="prefix"></param>
        /// <param name="showHead"></param>
        public static void Log(TextWriter logger, StackTrace stackTrace, string prefix, bool showHead)
        {
#if DEBUG
            Debug.AssertIsNotNull(stackTrace);
#endif
            ArgumentValidation.CheckNull(nameof(logger), logger);
            ArgumentValidation.CheckNull(nameof(stackTrace), stackTrace);

            prefix = prefix ?? String.Empty;

            if (showHead)
            {
                logger.Write(prefix);
                logger.WriteLine("--- STACK TRACE ---");
            }

            StackFrame[] frames = stackTrace.GetFrames();
            if (frames == null)
            {
                return;
            }

            foreach (StackFrame stackFrame in frames)
            {
                MethodBase method = stackFrame.GetMethod();
                logger.Write(prefix);
                logger.Write($"at {method.DeclaringType}.{method.Name}");

                string fileName = Path.GetFileName(stackFrame.GetFileName());
                if (fileName != null)
                {
                    logger.Write($"({fileName}:{stackFrame.GetFileLineNumber()})");
                }
                else
                {
                    logger.Write($"({stackFrame.GetNativeOffset()}:{stackFrame.GetILOffset()})");
                }
                logger.WriteLine();
            }
        }

        #endregion

        #region 互斥体调用

        /// <summary>
        /// 互斥体调用
        /// </summary>
        /// <param name="name"></param>
        /// <param name="handler"></param>
        public static void Mutex(string name, Action handler)
        {
            ArgumentValidation.CheckNull("name", name);
            ArgumentValidation.CheckNull("handler", handler);

            using (Mutex mutex = new Mutex(false, name))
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
        /// 互斥体调用
        /// </summary>
        /// <typeparam name="TR"></typeparam>
        /// <param name="name"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static TR Mutex<TR>(string name, Func<TR> handler)
        {
            ArgumentValidation.CheckNull("name", name);
            ArgumentValidation.CheckNull("handler", handler);

            using (Mutex mutex = new Mutex(false, name))
            {
                mutex.WaitOne();
                try
                {
                    return handler();
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        #endregion

        #region 批量复制

        /// <summary>
        /// 批量复制来源文件夹中的所有内容到目标文件夹下，包括文件和子文件夹，允许覆盖现有文件
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        public static void BatchCopy(string sourceDirectory, string targetDirectory)
        {
            ArgumentValidation.CheckEmpty("sourceDirectory", sourceDirectory);
            ArgumentValidation.CheckEmpty("targetDirectory", targetDirectory);
            BatchCopyImpl(sourceDirectory, targetDirectory, null);
        }

        /// <summary>
        /// 批量复制来源文件夹中的所有内容到目标文件夹下，包括文件和子文件夹，允许覆盖现有文件
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="predicate"></param>
        public static void BatchCopy(string sourceDirectory, string targetDirectory, Predicate<FileInfo> predicate)
        {
            ArgumentValidation.CheckEmpty("sourceDirectory", sourceDirectory);
            ArgumentValidation.CheckEmpty("targetDirectory", targetDirectory);
            BatchCopyImpl(sourceDirectory, targetDirectory, predicate);
        }

        /// <summary>
        /// 批量复制来源文件夹中的所有内容到目标文件夹下，包括文件和子文件夹，允许覆盖现有文件
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="predicate"></param>
        private static void BatchCopyImpl(string sourceDirectory, string targetDirectory, Predicate<FileInfo> predicate)
        {
            DirectoryInfo sourceDirectoryInfo = new DirectoryInfo(sourceDirectory);
            foreach (DirectoryInfo sourceChildDirectory in sourceDirectoryInfo.GetDirectories())
            {
                string targetChildDirectory = Path.Combine(targetDirectory, sourceChildDirectory.Name);
                if (!Directory.Exists(targetChildDirectory))
                {
                    Directory.CreateDirectory(targetChildDirectory);
                }
                BatchCopy(sourceChildDirectory.FullName, targetChildDirectory);
            }

            foreach (FileInfo sourceFileInfo in sourceDirectoryInfo.GetFiles())
            {
                if (predicate == null || predicate(sourceFileInfo))
                {
                    sourceFileInfo.CopyTo(Path.Combine(targetDirectory, sourceFileInfo.Name), true);
                }
            }
        }

        #endregion

        /// <summary>
        /// 获取数值的数字位数
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static int GetDigitCount(int number)
        {
            number = Math.Abs(number);
            int count = 0;
            while(number > 0)
            {
                number = number / 10;
                count++;
            }
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static string TrimEnd(string value, string end)
        {
            if(String.IsNullOrEmpty(value) || String.IsNullOrEmpty(end))
            {
                return value;
            }

            if (value.EndsWith(value))
            {
                value = value.Substring(0, value.Length - end.Length);
            }

            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] ReadAllBytes(Stream stream)
        {
            return ReadAllBytes(stream, 102400);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        public static byte[] ReadAllBytes(Stream stream, int bufferSize)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);

            MemoryStream ms = new MemoryStream();
            byte[] buffer = new byte[bufferSize];
            int count;
            while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                ms.Write(buffer, 0, count);
            }
            ms.Flush();
            return ms.ToArray();
        }

        /// <summary>
        /// 获取内核程序集所在目录
        /// </summary>
        /// <returns></returns>
        public static string GetKernelAssemblyDirectory()
        {
            // 注意这里采用EscapedCodeBase而不是CodeBase
            Uri uri = new Uri(Assembly.GetExecutingAssembly().Location);
            return Path.GetDirectoryName(uri.LocalPath);
        }

        /// <summary>
        /// 获取基础目录（可用于计算配置文件中的相对路径）
        /// </summary>
        /// <returns></returns>
        public static string GetBaseDirectory()
        {
            return AppContext.BaseDirectory;
        }

        /// <summary>
        /// 获取类型固定的唯一标识，不是固定标识则抛出异常
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Comb GetTypeFixedId(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            Guid result = type.IsDefined(GuidAttributeType, false) ? type.GUID : Guid.Empty;
            if (result == Guid.Empty)
            {
                throw new CodeException(Formatter.String(Resources.Ex_Ea_Util_GetTypeId_CombIsNotDefined, type));
            }
            try
            {
                return Comb.NewComb(result);
            }
            catch(Exception ex)
            {
                throw new CodeException(Formatter.String(Resources.Ex_Ea_Util_GetTypeId_CombIsInvalid, type), ex);
            }
        }

        /// <summary>
        /// 尝试获取类型固定的唯一标识，无固定标识返回假
        /// </summary>
        /// <param name="type"></param>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public static bool TryGetTypeFixedId(Type type, out Comb typeId)
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            Guid result = type.IsDefined(GuidAttributeType, false) ? type.GUID : Guid.Empty;
            if (result == Guid.Empty)
            {
                typeId = Comb.Empty;
                return false;
            }

            try
            {
                typeId = Comb.NewComb(result);
                return true;
            }
            catch (Exception ex)
            {
                throw new CodeException(Formatter.String(Resources.Ex_Ea_Util_GetTypeId_CombIsInvalid, type), ex);
            }
        }

        /// <summary>
        /// 生成随机字节数组，可用于生成IV、盐值等场景
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static byte[] GenerateRandomBytes(int size)
        {
            ArgumentValidation.CheckRange(nameof(size), size, 1, 9999);
            byte[] randomBytes = new byte[size];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        #region 二进制序列化

        /// <summary>
        /// 二进制序列化
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static byte[] Serialize<T>(T obj)
        {
            ArgumentValidation.CheckNull(nameof(obj), obj);

            using (MemoryStream ms = new MemoryStream())
            {
                Serializer.Serialize<T>(ms, obj);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static object Deserialize(Type type, byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            try
            {
                MemoryStream ms = new MemoryStream(bytes);
                return Serializer.Deserialize(type, ms);
            }
            catch(Exception ex)
            {
                throw new EaException($"Cannot deserialize {type}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static object Deserialize(Type type, Stream stream)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(stream), stream);
            return Serializer.Deserialize(type, stream);
        }

        #endregion

        #region 默认字节化

        /// <summary>
        /// 默认字节化
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytes(object value)
        {
            ArgumentValidation.CheckNull("value", value);
            
            if (value is bool)
            {
                return BitConverter.GetBytes((bool)value);
            }
            if (value is char)
            {
                return BitConverter.GetBytes((char)value);
            }
            if (value is double)
            {
                return BitConverter.GetBytes((double)value);
            }
            if (value is float)
            {
                return BitConverter.GetBytes((float)value);
            }
            if (value is int)
            {
                return BitConverter.GetBytes((int)value);
            }
            if (value is long)
            {
                return BitConverter.GetBytes((long)value);
            }
            if (value is short)
            {
                return BitConverter.GetBytes((short)value);
            }
            if (value is uint)
            {
                return BitConverter.GetBytes((uint)value);
            }
            if (value is ulong)
            {
                return BitConverter.GetBytes((ulong)value);
            }
            if (value is ushort)
            {
                return BitConverter.GetBytes((ushort)value);
            }
            if (value is Comb)
            {
                return ((Comb)value).ToByteArray();
            }
            if (value is string)
            {
                return Encoding.UTF8.GetBytes((string) value);
            }
            if (value is DataKey)
            {
                return ((DataKey) value).ToByteArray();
            }
            if (value.GetType().IsEnum)
            {
                return BitConverter.GetBytes((int)value);
            }

            throw new NotSupportedException(value.GetType().FullName);
        }

        #endregion

        /// <summary>
        /// 比较并写入文本（当文件存在并且内容相同时不写入），返回结果说明是否发生写入
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static bool CompareFileAndWrite(string filePath, string content)
        {
            ArgumentValidation.CheckNull(nameof(filePath), filePath);
            ArgumentValidation.CheckNull(nameof(content), content);

            if (File.Exists(filePath) && (File.ReadAllText(filePath) == content))
            {
                return false;
            }

            File.WriteAllText(filePath, content);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public static CultureInfo GetCultureInfo(int lcid)
        {
            switch (lcid)
            {
                case 0x0004:
                    return CultureInfo.GetCultureInfo("zh-Hans");

                case 0x7C04:
                    return CultureInfo.GetCultureInfo("zh-Hant");

                default:
                    return CultureInfo.GetCultureInfo(lcid);
            }
        }

        /// <summary>
        /// 获取指定程序集的准确版本，优先使用文件版本
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public static Version GetVersion(Assembly assembly)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);

            // 使用文件版本
            object[] attrs = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
            if (attrs.Length > 0)
            {
                AssemblyFileVersionAttribute attr = (AssemblyFileVersionAttribute)attrs[0];
                return new Version(attr.Version);
            }

            // 尝试使用其它版本
            attrs = assembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
            if (attrs.Length > 0)
            {
                AssemblyInformationalVersionAttribute attr = (AssemblyInformationalVersionAttribute)attrs[0];
                return new Version(attr.InformationalVersion);
            }

            return assembly.GetName().Version;
        }

        /// <summary>
        /// 正则匹配
        /// </summary>
        /// <param name="target"></param>
        /// <param name="regex"></param>
        /// <param name="resultIndex"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        public static string StringMatch(string target, string regex, int resultIndex, string group)
        {
            if (String.IsNullOrEmpty(regex))
            {
                return target;
            }

            if (target == null)
            {
                return null;
            }

            MatchCollection matches = Regex.Matches(target, regex);
            if (matches.Count == 0)
            {
                return null;
            }

            if (resultIndex >= 0 && resultIndex < matches.Count)
            {
                Match match = matches[resultIndex];
                if (String.IsNullOrEmpty(group))
                {
                    return match.Value;
                }
                return match.Groups[group].Value;
            }

            return null;
        }

        #region 二进制压缩

        /// <summary>
        /// 压缩二进制
        /// </summary>
        /// <param name="unzip"></param>
        /// <returns></returns>
        public static byte[] Zip(byte[] unzip)
        {
            ArgumentValidation.CheckNull(nameof(unzip), unzip);
            MemoryStream ms = new MemoryStream();
            GZipStream gs = new GZipStream(ms, CompressionLevel.Optimal);
            gs.Write(unzip);
            gs.Close();
            return ms.ToArray();
        }

        /// <summary>
        /// 解压二进制
        /// </summary>
        /// <param name="zip"></param>
        /// <returns></returns>
        public static byte[] Unzip(byte[] zip)
        {
            ArgumentValidation.CheckNull(nameof(zip), zip);
            GZipStream gs = new GZipStream(new MemoryStream(zip), CompressionMode.Decompress);
            MemoryStream ms = new MemoryStream();
            byte[] bytes = new byte[40960];
            int n;
            while ((n = gs.Read(bytes, 0, bytes.Length)) > 0)
            {
                ms.Write(bytes, 0, n);
            }
            gs.Close();
            return ms.ToArray();
        }

        #endregion

        #region 文本压缩

        /// <summary>
        /// 压缩文本，utf8编码、压缩、并转换为Url友好的Base64编码形式
        /// </summary>
        /// <param name="unzipText"></param>
        /// <returns></returns>
        public static string ZipBase64Url(string unzipText)
        {
            if (string.IsNullOrEmpty(unzipText))
            {
                return unzipText;
            }

            using (MemoryStream ms = new MemoryStream())
            {
                using (BrotliStream bs = new BrotliStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                {
                    bs.Write(Encoding.UTF8.GetBytes(unzipText));
                }
                return Base64UrlSafe.GetString(ms.ToArray());
            }
        }

        /// <summary>
        /// 解压缩文本，将Url友好的Base64编码形式文本解码、解压缩、再采用utf8解码为文本
        /// </summary>
        /// <param name="zipText"></param>
        /// <param name="maxDecompressedSize">最大解压大小，防止压缩炸弹</param>
        /// <returns></returns>
        public static string UnzipBase64Url(string zipText, int maxDecompressedSize = 10 * 1024 * 1024)
        {
            if (string.IsNullOrEmpty(zipText))
            {
                return zipText;
            }

            byte[] compressedBytes = Base64UrlSafe.GetBytes(zipText);

            using var input = new MemoryStream(compressedBytes);
            using var brotli = new BrotliStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();

            // 手动读取并限制大小
            byte[] buffer = new byte[8192]; // 8KB 缓冲区
            int bytesRead;
            long totalBytes = 0;

            while ((bytesRead = brotli.Read(buffer, 0, buffer.Length)) > 0)
            {
                totalBytes += bytesRead;
                if (totalBytes > maxDecompressedSize)
                {
                    throw new ArgumentException($"解压文件大小超限（上限：{Formatter.MemorySize(maxDecompressedSize)}）。", nameof(zipText));
                }
                output.Write(buffer, 0, bytesRead);
            }

            return Encoding.UTF8.GetString(output.ToArray());
        }

        #endregion

        /// <summary>
        /// 转换字符串的全角字符为半角字符
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ToDbc(string input)
        {
            if (String.IsNullOrEmpty(input))
            {
                return input;
            }

            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char chr = chars[i];
                if (chr == 12288)
                {
                    chars[i] = (char)32;
                    continue;
                }
                if (chr > 65280 && chr < 65375)
                {
                    chars[i] = (char)(chr - 65248);
                }
            }
            return new String(chars);
        }

    }
}
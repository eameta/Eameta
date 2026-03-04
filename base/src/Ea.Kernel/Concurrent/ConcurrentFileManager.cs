using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Text;

namespace Ea.Concurrent
{
    /// <summary>
    /// 可并发的文件管理器，协调指定目录下的所有文件的并发操作
    /// </summary>
    public sealed class ConcurrentFileManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly string rootDirectory;
        // 静态锁用于目录创建
        private static readonly object _directoryCreationLock = new object();

        /// <summary>
        /// 运行时文件管理器，提供多线程安全的文件操作
        /// </summary>
        /// <param name="rootDirectory"></param>
        public ConcurrentFileManager(string rootDirectory)
        {
            ArgumentValidation.CheckNull(nameof(rootDirectory), rootDirectory);
            this.rootDirectory = rootDirectory;
        }

        /// <summary>
        /// 根目录名称，在此目录之下的所有文件操作都由本文件管理器管理
        /// </summary>
        public string RootDirectory
        {
            get { return rootDirectory; }
        }

        /// <summary>
        /// 尝试读取指定路径文件的文本内容
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public bool TryRead(string relativeFilePath, out string content)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);

            byte[] bytes;
            if (TryRead(relativeFilePath, out bytes))
            {
                content = Encoding.UTF8.GetString(bytes);
                return true;
            }

            content = null;
            return false;
        }

        /// <summary>
        /// 尝试读取指定路径文件的二进制内容
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public bool TryRead(string relativeFilePath, out byte[] content)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);

            byte[] buffer = null;
            if (TryRead(relativeFilePath, delegate(FileStream stream)
                                                        {
                                                            int offset = 0;
                                                            long length = stream.Length;
                                                            if (length > Int32.MaxValue)
                                                            {
                                                                throw new EaException("文件过大，不能直接读取。");
                                                            }

                                                            int count = (int) length;
                                                            buffer = new byte[count];

                                                            int currentRead;
                                                            while ((currentRead = stream.Read(buffer, offset, count)) > 0)
                                                            {
                                                                offset += currentRead;
                                                                count -= currentRead;
                                                            }
                                                        }))
            {
                content = buffer;
                return true;
            }

            content = null;
            return false;
        }

        /// <summary>
        /// 尝试读取指定路径文件的二进制内容
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public bool TryRead(string relativeFilePath, Action<FileStream> handler)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            string absoluteFilePath = Path.Combine(RootDirectory, relativeFilePath);

            try
            {
                // 使用 FileMode.Open, FileAccess.Read, FileShare.Read
                // 如果文件不存在，File.Open 会抛出 FileNotFoundException。
                using (FileStream stream = File.Open(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    handler(stream);
                }
                return true;
            }
            catch (FileNotFoundException)
            {
                // 文件不存在，返回 false
                return false;
            }
            catch (IOException ex) // 捕获可能发生的 IOException，例如文件正被独占占用
            {
                Logger.Error($"读取文件时发生IO异常: {absoluteFilePath}", ex);
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error($"读取文件时发生未知异常: {absoluteFilePath}", ex);
                return false;
            }
        }

        /// <summary>
        /// 确保读取指定相对路径文件的文本内容，如果不存在该文件，则通过创建器创建内容，并保存返回
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="creator"></param>
        /// <returns></returns>
        public string EnsureReadString(string relativeFilePath, Func<string> creator)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);
            ArgumentValidation.CheckNull(nameof(creator), creator);

            string absoluteFilePath = Path.Combine(RootDirectory, relativeFilePath);
            EnsureDirectory(relativeFilePath); // 确保目录存在

            // 首先尝试直接读取
            try
            {
                // 尝试以共享读模式打开现有文件
                using (var fs = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new StreamReader(fs))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (FileNotFoundException)
            {
                // 文件不存在，需要创建
                try
                {
                    string content = creator();
                    ArgumentValidation.CheckNull(nameof(content), content);

                    // **关键步骤**: 以独占模式写入，防止多个线程同时创建文件
                    // 使用 FileMode.CreateNew，如果文件已存在会抛出异常，确保原子性。
                    using (var fs = new FileStream(absoluteFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    using (var writer = new StreamWriter(fs))
                    {
                        writer.Write(content);
                    }
                    return content;
                }
                catch (IOException) // 处理 CreateNew 时文件可能已被其他线程创建的情况
                {
                    // 很可能其他线程已经创建了文件，我们再次尝试读取
                    try
                    {
                        using (var fs = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var reader = new StreamReader(fs))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                    catch (Exception innerEx)
                    {
                        Logger.Error($"在回退读取时发生异常: {absoluteFilePath}", innerEx);
                        throw new EaException("文件创建后回退读取失败", innerEx);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"EnsureReadString 失败: {absoluteFilePath}", ex);
                throw;
            }
        }

        /// <summary>
        /// 确保读取指定相对路径文件的二进制内容，如果不存在该文件，则通过创建器创建内容，并保存返回
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="creator"></param>
        /// <returns></returns>
        public byte[] EnsureReadBinary(string relativeFilePath, Func<byte[]> creator)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);
            ArgumentValidation.CheckNull(nameof(creator), creator);

            string absoluteFilePath = Path.Combine(RootDirectory, relativeFilePath);
            EnsureDirectory(relativeFilePath); // 确保目录存在

            // 首先尝试直接读取
            try
            {
                // 尝试以共享读模式打开现有文件
                using (var fs = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (MemoryStream ms = new MemoryStream())
                {
                    fs.CopyTo(ms);
                    return ms.ToArray();
                }
            }
            catch (FileNotFoundException)
            {
                // 文件不存在，需要创建
                try
                {
                    byte[] content = creator();
                    ArgumentValidation.CheckNull(nameof(content), content);

                    // **关键步骤**: 以独占模式写入，防止多个线程同时创建文件
                    // 使用 FileMode.CreateNew，如果文件已存在会抛出异常，确保原子性。
                    using (var fs = new FileStream(absoluteFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        fs.Write(content, 0, content.Length);
                    }
                    return content;
                }
                catch (IOException) // 处理 CreateNew 时文件可能已被其他线程创建的情况
                {
                    // 很可能其他线程已经创建了文件，我们再次尝试读取
                    try
                    {
                        using (var fs = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fs.CopyTo(ms);
                            return ms.ToArray();
                        }
                    }
                    catch (Exception innerEx)
                    {
                        Logger.Error($"在回退读取时发生异常: {absoluteFilePath}", innerEx);
                        throw new EaException("文件创建后回退读取失败", innerEx);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"EnsureReadString 失败: {absoluteFilePath}", ex);
                throw;
            }
        }

        /// <summary>
        /// 确保将指定文本内容写入指定相对路径文件，如果不存在该文件，则创建并写入
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public void EnsureWriteString(string relativeFilePath, string content)
        {
            EnsureWrite(relativeFilePath,
                            delegate(FileStream fs)
                                {
                                    // 这里不释放文件流（leaveOpen = true）
                                    using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8, leaveOpen: true))
                                    {
                                        writer.Write(content);
                                        writer.Flush();
                                    }
                                });
        }

        /// <summary>
        /// 确保将指定文本内容写入指定相对路径文件，如果不存在该文件，则创建并写入
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <param name="writeHandler"></param>
        /// <returns></returns>
        public void EnsureWrite(string relativeFilePath, Action<FileStream> writeHandler)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);
            ArgumentValidation.CheckNull(nameof(writeHandler), writeHandler);

            EnsureDirectory(relativeFilePath);
            string absoluteFilePath = Path.Combine(RootDirectory, relativeFilePath);

            try
            {
                // 使用 FileMode.Create 会覆盖已存在的文件。
                // 使用 FileShare.None 确保在写入时独占文件。
                using (FileStream fs = new FileStream(absoluteFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    writeHandler(fs);
                    fs.Flush();
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"写入文件失败: {absoluteFilePath}", ex);
                throw;
            }
        }

        /// <summary>
        /// 确保将指定文本内容写入指定相对路径文件，如果不存在该文件，则创建并写入
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <returns></returns>
        private void EnsureDirectory(string relativeFilePath)
        {
            if (relativeFilePath.IndexOf(Path.DirectorySeparatorChar) < 0)
            {
                return; // 没有目录部分
            }

            string absoluteDirPath = Path.GetDirectoryName(Path.Combine(RootDirectory, relativeFilePath));

            if (Directory.Exists(absoluteDirPath))
            {
                return;
            }

            lock (_directoryCreationLock) // 使用一个简单的锁来防止多个线程同时创建同一个目录
            {
                if (!Directory.Exists(absoluteDirPath))
                {
                    try
                    {
                        Directory.CreateDirectory(absoluteDirPath);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Failed to create directory: {absoluteDirPath}", ex);
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 确保删除指定相对路径文件，如果不存在该文件则忽略
        /// </summary>
        /// <param name="relativeFilePath"></param>
        /// <returns></returns>
        public void Delete(string relativeFilePath)
        {
            ArgumentValidation.CheckEmpty(nameof(relativeFilePath), relativeFilePath);

            string absoluteFilePath = Path.Combine(RootDirectory, relativeFilePath);

            try
            {
                if (File.Exists(absoluteFilePath))
                {
                    // 删除文件本身不需要通过 FileStream 锁定，但可以先尝试以独占模式打开文件以确保没有其他进程正在使用它，然后再删除。
                    // 一个更简单的做法是直接删除，并处理可能因文件被占用导致的异常。
                    File.Delete(absoluteFilePath);
                    Logger.DebugFormat("Deleted file: {0}", absoluteFilePath);
                }
                else
                {
                    Logger.DebugFormat("Ignore deleting file: {0}", absoluteFilePath);
                }
            }
            catch (IOException ex)
            {
                Logger.Error($"删除文件失败（文件可能正在被使用）: {absoluteFilePath}", ex);
                throw; // 或者根据你的需求处理，例如返回false或忽略
            }
        }
    }
}
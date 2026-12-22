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
using System.Text.Json;

namespace Ea.Upload
{
    /// <summary>
    /// 分片上传会话管理器（单服务器；会话目录位于 Kernel.TempDir 下）
    /// </summary>
    public sealed class ChunkedUploadManager
    {
        /// <summary>
        /// 会话元数据文件名（过期清理只认这个文件，避免误删其他临时文件）
        /// </summary>
        public const string META_FILE_NAME = "upload.meta.json";

        /// <summary>
        /// 默认分片大小（5MB）
        /// </summary>
        public const int DEFAULT_PART_SIZE = 5 * 1024 * 1024;

        /// <summary>
        /// 最小分片大小（64KB）
        /// </summary>
        public const int MIN_PART_SIZE = 64 * 1024;

        /// <summary>
        /// 最大分片大小（16MB，低于 IIS/Kestrel/YARP 默认 30MB 请求体上限）
        /// </summary>
        public const int MAX_PART_SIZE = 16 * 1024 * 1024;

        /// <summary>
        /// 默认最大分片数
        /// </summary>
        public const int DEFAULT_MAX_CHUNKS = 10000;

        /// <summary>
        /// 默认技术总上限（20GB；业务上限仍由 ApplicationCustom 决定）
        /// </summary>
        public const long DEFAULT_MAX_TOTAL_SIZE = 20L * 1024 * 1024 * 1024;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = false
        };

        private readonly string rootPath;
        private readonly TemporaryDirectoryManager tempDir;
        private readonly ConcurrentDictionary<string, object> syncRoots = new ConcurrentDictionary<string, object>();
        private readonly object cleanLocker = new object();
        private DateTime lastCleanUtc = DateTime.MinValue;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootPath">临时目录根路径（通常是 Kernel.TempDir 的根）</param>
        public ChunkedUploadManager(string rootPath)
        {
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                throw new ArgumentException("临时目录不能为空。", nameof(rootPath));
            }

            this.rootPath = Path.GetFullPath(rootPath);
            Directory.CreateDirectory(this.rootPath);
            tempDir = new TemporaryDirectoryManager(this.rootPath);
        }

        /// <summary>
        /// 临时目录根路径
        /// </summary>
        public string RootPath
        {
            get { return rootPath; }
        }

        /// <summary>
        /// 创建分片上传会话
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="mimeType"></param>
        /// <param name="totalSize"></param>
        /// <param name="partSize"></param>
        /// <param name="identityId"></param>
        /// <param name="bfieldId"></param>
        /// <param name="hostId"></param>
        /// <param name="maxTotalSize"></param>
        /// <param name="maxChunks"></param>
        /// <returns></returns>
        public ChunkedUploadSession CreateSession(string fileName, string mimeType, long totalSize, int partSize, string identityId, string bfieldId, string hostId, long maxTotalSize = DEFAULT_MAX_TOTAL_SIZE, int maxChunks = DEFAULT_MAX_CHUNKS)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ChunkedUploadException("文件名不能为空。", ChunkedUploadError.InvalidRequest);
            }
            if (totalSize <= 0)
            {
                throw new ChunkedUploadException("文件大小必须大于 0。", ChunkedUploadError.InvalidRequest);
            }
            if (totalSize > maxTotalSize)
            {
                throw new ChunkedUploadException("文件大小超过分片上传技术上限。", ChunkedUploadError.TooLarge);
            }

            partSize = partSize <= 0 ? DEFAULT_PART_SIZE : partSize;
            partSize = Math.Min(Math.Max(partSize, MIN_PART_SIZE), MAX_PART_SIZE);

            int partCount = (int)((totalSize + partSize - 1) / partSize);
            if (partCount <= 0 || partCount > maxChunks)
            {
                throw new ChunkedUploadException("分片数量超过上限，请增大分片大小。", ChunkedUploadError.TooLarge);
            }

            Comb uploadId = Comb.NewComb();
            ChunkedUploadSession session = new ChunkedUploadSession
            {
                UploadId = uploadId.ToString(),
                TemporaryFileId = Comb.NewComb().ToString(),
                FileName = fileName,
                MimeType = mimeType,
                TotalSize = totalSize,
                PartSize = partSize,
                PartCount = partCount,
                ReceivedBytes = 0,
                CreatedAtUtc = DateTime.UtcNow,
                IdentityId = identityId,
                BfieldId = bfieldId,
                HostId = hostId
            };

            tempDir.NewDirectoryPath(uploadId);
            Save(session);

            using (File.Create(GetTargetFilePath(session)))
            {
            }

            return session;
        }

        /// <summary>
        /// 获取会话（不存在或标识无效时抛出异常）
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        public ChunkedUploadSession GetSession(string uploadId)
        {
            if (!TryParseComb(uploadId, out Comb comb))
            {
                throw new ChunkedUploadException("分片上传会话标识无效。", ChunkedUploadError.InvalidRequest);
            }

            ChunkedUploadSession session = Load(comb);
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不存在或已过期。", ChunkedUploadError.NotFound);
            }
            return session;
        }

        /// <summary>
        /// 尝试获取会话（不存在或标识无效时返回 null）
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        public ChunkedUploadSession TryGetSession(string uploadId)
        {
            if (!TryParseComb(uploadId, out Comb comb))
            {
                return null;
            }
            return Load(comb);
        }

        /// <summary>
        /// 获取会话目录
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        public string GetSessionDirectory(string uploadId)
        {
            if (!TryParseComb(uploadId, out Comb comb))
            {
                throw new ChunkedUploadException("分片上传会话标识无效。", ChunkedUploadError.InvalidRequest);
            }
            return tempDir.GetDirectoryPath(comb);
        }

        /// <summary>
        /// 获取分片合并后的临时文件路径（与 LocalFileStorage 的 FileMoveCommand 同源）
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        public string GetTargetFilePath(ChunkedUploadSession session)
        {
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不能为空。", ChunkedUploadError.InvalidRequest);
            }
            if (!TryParseComb(session.TemporaryFileId, out Comb comb))
            {
                throw new ChunkedUploadException("分片上传临时文件标识无效。", ChunkedUploadError.InvalidRequest);
            }
            return tempDir.GetFilePath(comb);
        }

        /// <summary>
        /// 追加一个分片（必须按 index 顺序；重复分片幂等返回当前已接收字节数）
        /// </summary>
        /// <param name="session"></param>
        /// <param name="index"></param>
        /// <param name="contentLength"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public long AppendPart(ChunkedUploadSession session, int index, long contentLength, Stream content)
        {
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不能为空。", ChunkedUploadError.InvalidRequest);
            }
            if (content == null)
            {
                throw new ChunkedUploadException("分片数据不能为空。", ChunkedUploadError.InvalidRequest);
            }

            object syncRoot = GetSyncRoot(session.UploadId);
            lock (syncRoot)
            {
                ChunkedUploadSession current = GetSession(session.UploadId);
                if (current.Completed)
                {
                    throw new ChunkedUploadException("上传已完成。", ChunkedUploadError.Conflict);
                }
                if (index < 0 || index >= current.PartCount)
                {
                    throw new ChunkedUploadException("分片序号无效。", ChunkedUploadError.InvalidRequest);
                }

                long offset = (long)index * current.PartSize;
                long expectedLength = Math.Min(current.PartSize, current.TotalSize - offset);
                if (contentLength != expectedLength)
                {
                    throw new ChunkedUploadException(
                        string.Format("分片长度不正确（期望 {0} 字节，实际 {1} 字节）。", expectedLength, contentLength),
                        ChunkedUploadError.InvalidRequest);
                }

                string targetPath = GetTargetFilePath(current);
                try
                {
                    using (FileStream target = new FileStream(targetPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
                    {
                        if (target.Length == offset + expectedLength)
                        {
                            // 响应丢失后的重复片：已接收，直接返回
                            return target.Length;
                        }
                        if (target.Length != offset)
                        {
                            throw new ChunkedUploadException(
                                string.Format("分片顺序不正确（当前已接收 {0} 字节）。", target.Length),
                                ChunkedUploadError.Conflict,
                                target.Length);
                        }

                        target.Seek(offset, SeekOrigin.Begin);
                        CopyExactly(content, target, expectedLength);
                        target.Flush();
                        current.ReceivedBytes = target.Length;
                    }
                }
                catch (IOException ex)
                {
                    throw new ChunkedUploadException("分片正在被其他请求写入，请重试。", ChunkedUploadError.Conflict, 0, ex);
                }

                Save(current);
                return current.ReceivedBytes;
            }
        }

        /// <summary>
        /// 标记会话完成（校验最终文件长度）
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        public ChunkedUploadSession CompleteSession(ChunkedUploadSession session)
        {
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不能为空。", ChunkedUploadError.InvalidRequest);
            }

            object syncRoot = GetSyncRoot(session.UploadId);
            lock (syncRoot)
            {
                ChunkedUploadSession current = GetSession(session.UploadId);
                if (current.Completed)
                {
                    return current;
                }

                string targetPath = GetTargetFilePath(current);
                if (!File.Exists(targetPath))
                {
                    throw new ChunkedUploadException("分片文件不存在。", ChunkedUploadError.Conflict);
                }

                long length = new FileInfo(targetPath).Length;
                if (length != current.TotalSize)
                {
                    throw new ChunkedUploadException(
                        string.Format("文件大小与声明不一致（已接收 {0} 字节，声明 {1} 字节）。", length, current.TotalSize),
                        ChunkedUploadError.Conflict,
                        length);
                }

                current.ReceivedBytes = length;
                current.Completed = true;
                Save(current);
                return current;
            }
        }

        /// <summary>
        /// 保存完成后的返回 JSON（重复 complete 直接返回，避免重复创建附件）
        /// </summary>
        /// <param name="session"></param>
        /// <param name="completedJson"></param>
        public void SetCompletedResult(ChunkedUploadSession session, string completedJson)
        {
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不能为空。", ChunkedUploadError.InvalidRequest);
            }

            object syncRoot = GetSyncRoot(session.UploadId);
            lock (syncRoot)
            {
                ChunkedUploadSession current = GetSession(session.UploadId);
                current.Completed = true;
                current.CompletedJson = completedJson;
                Save(current);
            }
        }

        /// <summary>
        /// 中止会话并删除未完成的临时文件（仅处理本管理器生成的路径）
        /// </summary>
        /// <param name="session"></param>
        public void Abort(ChunkedUploadSession session)
        {
            if (session == null)
            {
                return;
            }

            object syncRoot = GetSyncRoot(session.UploadId);
            lock (syncRoot)
            {
                ChunkedUploadSession current = TryGetSession(session.UploadId);
                if (current == null)
                {
                    return;
                }

                string targetPath = GetTargetFilePath(current);
                tempDir.TryDeleteFile(targetPath);

                string directory = GetSessionDirectory(current.UploadId);
                tempDir.TryDeleteDirectory(directory);
            }
        }

        /// <summary>
        /// 清理过期会话（只处理带 upload.meta.json 的会话目录，不碰其他临时文件）
        /// </summary>
        /// <param name="expire"></param>
        /// <returns></returns>
        public int CleanExpired(TimeSpan expire)
        {
            if (expire < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(expire));
            }

            int deleted = 0;
            DateTime utcNow = DateTime.UtcNow;

            foreach (DirectoryInfo hourDirectory in tempDir.GetHourDirectories())
            {
                DirectoryInfo[] sessionDirectories;
                try
                {
                    sessionDirectories = hourDirectory.GetDirectories();
                }
                catch (DirectoryNotFoundException)
                {
                    continue;
                }
                catch (UnauthorizedAccessException)
                {
                    continue;
                }

                foreach (DirectoryInfo sessionDirectory in sessionDirectories)
                {
                    string metaPath = Path.Combine(sessionDirectory.FullName, META_FILE_NAME);
                    if (!File.Exists(metaPath))
                    {
                        continue;
                    }

                    ChunkedUploadSession session;
                    try
                    {
                        session = JsonSerializer.Deserialize<ChunkedUploadSession>(File.ReadAllText(metaPath), JsonOptions);
                    }
                    catch
                    {
                        // 元数据损坏时不在这里删除，避免误删无法判定的数据
                        continue;
                    }

                    if (session == null || !session.IsExpired(utcNow, expire))
                    {
                        continue;
                    }

                    lock (GetSyncRoot(session.UploadId))
                    {
                        ChunkedUploadSession current;
                        try
                        {
                            current = TryGetSession(session.UploadId);
                        }
                        catch (ChunkedUploadException)
                        {
                            continue;
                        }

                        if (current == null || !current.IsExpired(utcNow, expire))
                        {
                            continue;
                        }

                        tempDir.TryDeleteFile(GetTargetFilePath(current));
                        tempDir.TryDeleteDirectory(GetSessionDirectory(current.UploadId));
                        deleted++;
                    }
                }
            }

            return deleted;
        }

        /// <summary>
        /// 按间隔惰性触发过期清理（单飞；未到间隔直接返回 0）
        /// </summary>
        /// <param name="expire"></param>
        /// <param name="interval"></param>
        /// <returns></returns>
        public int CleanExpiredIfDue(TimeSpan expire, TimeSpan interval)
        {
            if (expire < TimeSpan.Zero)
            {
                expire = TimeSpan.Zero;
            }
            if (interval < TimeSpan.Zero)
            {
                interval = TimeSpan.Zero;
            }

            lock (cleanLocker)
            {
                DateTime utcNow = DateTime.UtcNow;
                if (utcNow - lastCleanUtc < interval)
                {
                    return 0;
                }
                lastCleanUtc = utcNow;
                return CleanExpired(expire);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        private object GetSyncRoot(string uploadId)
        {
            return syncRoots.GetOrAdd(uploadId, key => new object());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        private ChunkedUploadSession Load(Comb uploadId)
        {
            string directory = tempDir.GetDirectoryPath(uploadId);
            string metaPath = Path.Combine(directory, META_FILE_NAME);
            if (!File.Exists(metaPath))
            {
                return null;
            }

            try
            {
                return JsonSerializer.Deserialize<ChunkedUploadSession>(File.ReadAllText(metaPath), JsonOptions);
            }
            catch (Exception ex)
            {
                throw new ChunkedUploadException("读取分片上传会话失败。", ChunkedUploadError.InvalidRequest, 0, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="session"></param>
        private void Save(ChunkedUploadSession session)
        {
            string directory = tempDir.GetDirectoryPath(Comb.Parse(session.UploadId));
            Directory.CreateDirectory(directory);

            string metaPath = Path.Combine(directory, META_FILE_NAME);
            string tempPath = metaPath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(session, JsonOptions));
            File.Move(tempPath, metaPath, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="comb"></param>
        /// <returns></returns>
        private static bool TryParseComb(string text, out Comb comb)
        {
            comb = Comb.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            return Comb.TryParse(text.Trim(), out comb) && !comb.IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="count"></param>
        private static void CopyExactly(Stream source, Stream target, long count)
        {
            byte[] buffer = new byte[81920];
            long remaining = count;
            while (remaining > 0)
            {
                int read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                if (read <= 0)
                {
                    throw new ChunkedUploadException("分片数据不完整。", ChunkedUploadError.InvalidRequest);
                }
                target.Write(buffer, 0, read);
                remaining -= read;
            }
        }
    }
}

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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Json;
using Ea.Security;
using Ea.FileStoring;
using Ea.Upload;
using SixLabors.ImageSharp;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 文件上传处理页面基类
    /// </summary>
    [DesignIgnore]
    public abstract class FileUpload: AbstractAsyncHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 动作参数名
        /// </summary>
        public const string PARAM_ACTION = "action";

        /// <summary>
        /// 初始化分片会话
        /// </summary>
        public const string ACTION_INIT = "init";

        /// <summary>
        /// 上传分片
        /// </summary>
        public const string ACTION_PART = "part";

        /// <summary>
        /// 完成合并
        /// </summary>
        public const string ACTION_COMPLETE = "complete";

        /// <summary>
        /// 中止会话
        /// </summary>
        public const string ACTION_ABORT = "abort";

        /// <summary>
        /// 会话标识参数名
        /// </summary>
        public const string PARAM_UPLOAD_ID = "uploadId";

        /// <summary>
        /// 分片序号参数名
        /// </summary>
        public const string PARAM_INDEX = "index";

        /// <summary>
        /// 文件名参数名
        /// </summary>
        public const string PARAM_FILE_NAME = "fileName";

        /// <summary>
        /// 文件大小参数名
        /// </summary>
        public const string PARAM_FILE_SIZE = "fileSize";

        /// <summary>
        /// MIME 类型参数名
        /// </summary>
        public const string PARAM_MIME_TYPE = "mimeType";

        /// <summary>
        /// 分片大小参数名
        /// </summary>
        public const string PARAM_PART_SIZE = "partSize";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task ProcessRequestAsync()
        {
            string action;
            if (Request.Query.TryGetString(PARAM_ACTION, out action) && !string.IsNullOrEmpty(action))
            {
                await ProcessChunkedRequestAsync(action);
                return;
            }

            // 整文件直传（旧客户端/小文件）
            foreach (HttpFile file in Request.Files)
            {
                long maxFileSize = GetMaxFileSize(file.FileName);
                if (maxFileSize > 0 && file.ContentLength > maxFileSize)
                {
                    ReturnText(413, String.Format("文件“{0}”大小超过上限（{1}）。", file.FileName, Formatter.MemorySizeCompact(maxFileSize)));
                    return;
                }
            }

            JsonArray uploadFilesJson = await Process();
            await ReturnJson(uploadFilesJson);
        }

        /// <summary>
        /// 获取指定文件允许的最大字节数（0 表示不限制）
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        protected virtual long GetMaxFileSize(string fileName)
        {
            return 0;
        }

        /// <summary>
        /// 分片上传技术总上限（字节）
        /// </summary>
        /// <returns></returns>
        protected virtual long GetChunkMaxTotalSize()
        {
            return UploadConfiguration.GetCurrent().MaxTotalSize;
        }

        /// <summary>
        /// 分片数量上限
        /// </summary>
        /// <returns></returns>
        protected virtual int GetChunkMaxChunks()
        {
            return UploadConfiguration.GetCurrent().MaxChunks;
        }

        /// <summary>
        /// 当前上传绑定的字段标识（默认无）
        /// </summary>
        /// <returns></returns>
        protected virtual string GetChunkBfieldId()
        {
            return null;
        }

        /// <summary>
        /// 当前上传绑定的主数据标识（默认无）
        /// </summary>
        /// <returns></returns>
        protected virtual string GetChunkHostId()
        {
            return null;
        }

        /// <summary>
        /// 当前上传者身份标识
        /// </summary>
        /// <returns></returns>
        protected virtual string GetChunkIdentityId()
        {
            var user = HttpContext.User;
            return user == null || user.Identity == null ? null : user.Identity.Id.ToString();
        }

        /// <summary>
        /// 返回纯文本错误
        /// </summary>
        /// <param name="statusCode"></param>
        /// <param name="text"></param>
        protected void ReturnText(int statusCode, string text)
        {
            HttpResponse response = PrepareResponse("text/plain");
            response.Clear();
            response.StatusCode = statusCode;
            response.Write(text);
            response.Flush();
        }

        /// <summary>
        /// 返回指定状态码的 JSON
        /// </summary>
        /// <param name="statusCode"></param>
        /// <param name="jsonObject"></param>
        protected void ReturnJson(int statusCode, JsonNode jsonObject)
        {
            HttpResponse response = PrepareResponse("application/json");
            response.Clear();
            response.StatusCode = statusCode;
            response.Write(jsonObject == null ? String.Empty : jsonObject.ToJsonString());
            response.Flush();
        }

        /// <summary>
        /// 分片上传请求分发
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        private async Task ProcessChunkedRequestAsync(string action)
        {
            try
            {
                UploadConfiguration configuration = UploadConfiguration.GetCurrent();
                Kernel.ChunkedUploads.CleanExpiredIfDue(TimeSpan.FromHours(configuration.ChunkExpireHours), TimeSpan.FromHours(1));
            }
            catch
            {
                // 过期清理失败不影响当前上传
            }

            try
            {
                switch (action.ToLowerInvariant())
                {
                    case ACTION_INIT:
                        await ProcessChunkInitAsync();
                        break;
                    case ACTION_PART:
                        await ProcessChunkPartAsync();
                        break;
                    case ACTION_COMPLETE:
                        await ProcessChunkCompleteAsync();
                        break;
                    case ACTION_ABORT:
                        await ProcessChunkAbortAsync();
                        break;
                    default:
                        ReturnText(400, "不支持的 action。");
                        break;
                }
            }
            catch (ChunkedUploadException ex)
            {
                ReturnChunkError(ex);
            }
            catch (Exception ex)
            {
                string uploadId;
                Request.Query.TryGetString(PARAM_UPLOAD_ID, out uploadId);
                string indexText;
                Request.Query.TryGetString(PARAM_INDEX, out indexText);
                Logger.Error(String.Format("分片上传处理失败（action={0}, uploadId={1}, index={2}）。", action, uploadId, indexText), ex);
                Exception rootException = ex.GetBaseException();
                ReturnText(500, String.Format("分片上传处理失败（{0}，TraceId: {1}）。", rootException.GetType().Name, HttpContext.TraceId));
            }
        }

        /// <summary>
        /// 初始化分片会话
        /// </summary>
        /// <returns></returns>
        private async Task ProcessChunkInitAsync()
        {
            string fileName;
            Request.Query.TryGetString(PARAM_FILE_NAME, out fileName);

            string fileSizeText;
            long totalSize = 0;
            if (Request.Query.TryGetString(PARAM_FILE_SIZE, out fileSizeText))
            {
                Int64.TryParse(fileSizeText, out totalSize);
            }

            string mimeType;
            Request.Query.TryGetString(PARAM_MIME_TYPE, out mimeType);

            int partSize = UploadConfiguration.GetCurrent().ChunkSize;
            string partSizeText;
            int parsedPartSize;
            if (Request.Query.TryGetString(PARAM_PART_SIZE, out partSizeText) && Int32.TryParse(partSizeText, out parsedPartSize))
            {
                partSize = parsedPartSize;
            }

            if (string.IsNullOrWhiteSpace(fileName) || totalSize <= 0)
            {
                ReturnText(400, "文件名或文件大小无效。");
                return;
            }

            long maxFileSize = GetMaxFileSize(fileName);
            if (maxFileSize > 0 && totalSize > maxFileSize)
            {
                ReturnText(413, String.Format("文件“{0}”大小超过上限（{1}）。", fileName, Formatter.MemorySizeCompact(maxFileSize)));
                return;
            }

            ChunkedUploadSession session = Kernel.ChunkedUploads.CreateSession(
                fileName,
                mimeType,
                totalSize,
                partSize,
                GetChunkIdentityId(),
                GetChunkBfieldId(),
                GetChunkHostId(),
                GetChunkMaxTotalSize(),
                GetChunkMaxChunks());

            JsonObject result = new JsonObject();
            result.AddValue("uploadId", session.UploadId)
                  .AddValue("partSize", session.PartSize)
                  .AddValue("partCount", session.PartCount)
                  .AddValue("receivedBytes", session.ReceivedBytes);
            await ReturnJson(result);
        }

        /// <summary>
        /// 上传分片
        /// </summary>
        /// <returns></returns>
        private async Task ProcessChunkPartAsync()
        {
            string uploadId;
            Request.Query.TryGetString(PARAM_UPLOAD_ID, out uploadId);

            int index = -1;
            string indexText;
            if (Request.Query.TryGetString(PARAM_INDEX, out indexText))
            {
                Int32.TryParse(indexText, out index);
            }

            ChunkedUploadSession session = Kernel.ChunkedUploads.GetSession(uploadId);
            ValidateChunkSession(session);

            if (index < 0)
            {
                ReturnText(400, "分片序号无效。");
                return;
            }

            long contentLength;
            Stream content;

            if (Request.Raw.HasFormContentType)
            {
                if (Request.Files.Count != 1)
                {
                    ReturnText(400, "分片数据无效。");
                    return;
                }

                HttpFile file = Request.Files[0];
                contentLength = file.ContentLength;
                content = file.InputStream;
            }
            else
            {
                // 兼容旧客户端/直接以原始请求体上传分片的调用方
                long? rawContentLength = Request.Raw.ContentLength;
                if (!rawContentLength.HasValue || rawContentLength.Value <= 0)
                {
                    ReturnText(400, "分片数据无效。");
                    return;
                }

                contentLength = rawContentLength.Value;
                content = Request.Raw.Body;
            }

            long received = Kernel.ChunkedUploads.AppendPart(session, index, contentLength, content);

            JsonObject result = new JsonObject();
            result.AddValue("uploadId", session.UploadId)
                  .AddValue("receivedBytes", received)
                  .AddValue("partCount", session.PartCount)
                  .AddValue("partSize", session.PartSize);
            await ReturnJson(result);
        }

        /// <summary>
        /// 完成分片合并并复用现有落库流程
        /// </summary>
        /// <returns></returns>
        private async Task ProcessChunkCompleteAsync()
        {
            string uploadId;
            Request.Query.TryGetString(PARAM_UPLOAD_ID, out uploadId);

            ChunkedUploadSession session = Kernel.ChunkedUploads.GetSession(uploadId);
            ValidateChunkSession(session);

            if (session.Completed)
            {
                if (!string.IsNullOrEmpty(session.CompletedJson))
                {
                    await ReturnJson(JsonNode.Parse(session.CompletedJson));
                }
                else
                {
                    ReturnText(409, "上一次完成处理失败，请重新上传。");
                }
                return;
            }

            session = Kernel.ChunkedUploads.CompleteSession(session);
            string targetPath = Kernel.ChunkedUploads.GetTargetFilePath(session);

            UploadFile uploadFile = new UploadFile();
            uploadFile.FileName = session.FileName;
            uploadFile.MimeType = session.MimeType;
            uploadFile.Length = session.TotalSize;
            uploadFile.TemporaryFileId = Comb.Parse(session.TemporaryFileId);
            uploadFile.FixMimeType(RunningContext);

            using (FileStream hashStream = File.OpenRead(targetPath))
            {
                uploadFile.Hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, hashStream);
            }

            if (MimeTypeMapping.IsWebImage(uploadFile.MimeType))
            {
                try
                {
                    using (FileStream imageStream = File.OpenRead(targetPath))
                    {
                        Image image = Image.Load(imageStream);
                        uploadFile.Width = image.Width;
                        uploadFile.Height = image.Height;
                    }
                }
                catch
                {
                    // 忽略错误
                }
            }

            await OnUploadFileProcessed(uploadFile);

            JsonArray resultJson = new JsonArray();
            resultJson.Add(JsonUtil.Serialize(Kernel, uploadFile));
            Kernel.ChunkedUploads.SetCompletedResult(session, resultJson.ToJsonString());
            await ReturnJson(resultJson);
        }

        /// <summary>
        /// 中止分片会话
        /// </summary>
        /// <returns></returns>
        private async Task ProcessChunkAbortAsync()
        {
            string uploadId;
            Request.Query.TryGetString(PARAM_UPLOAD_ID, out uploadId);

            ChunkedUploadSession session = Kernel.ChunkedUploads.TryGetSession(uploadId);
            if (session != null)
            {
                ValidateChunkSession(session);
                Kernel.ChunkedUploads.Abort(session);
            }

            JsonObject result = new JsonObject();
            result.AddValue("success", true);
            await ReturnJson(result);
        }

        /// <summary>
        /// 校验会话身份与字段绑定，防止跨用户/跨字段拼接
        /// </summary>
        /// <param name="session"></param>
        private void ValidateChunkSession(ChunkedUploadSession session)
        {
            if (session == null)
            {
                throw new ChunkedUploadException("分片上传会话不存在。", ChunkedUploadError.NotFound);
            }

            string identityId = GetChunkIdentityId();
            if (!string.Equals(session.IdentityId ?? String.Empty, identityId ?? String.Empty, StringComparison.Ordinal))
            {
                throw new ChunkedUploadException("无权访问该上传会话。", ChunkedUploadError.NotFound);
            }

            string bfieldId = GetChunkBfieldId();
            if (!string.Equals(session.BfieldId ?? String.Empty, bfieldId ?? String.Empty, StringComparison.Ordinal))
            {
                throw new ChunkedUploadException("上传会话与当前字段不匹配。", ChunkedUploadError.NotFound);
            }

            string hostId = GetChunkHostId();
            if (!string.Equals(session.HostId ?? String.Empty, hostId ?? String.Empty, StringComparison.Ordinal))
            {
                throw new ChunkedUploadException("上传会话与当前数据不匹配。", ChunkedUploadError.NotFound);
            }
        }

        /// <summary>
        /// 分片上传错误映射为 4xx/5xx
        /// </summary>
        /// <param name="ex"></param>
        private void ReturnChunkError(ChunkedUploadException ex)
        {
            int statusCode;
            switch (ex.Error)
            {
                case ChunkedUploadError.NotFound:
                    statusCode = 404;
                    break;
                case ChunkedUploadError.Conflict:
                    statusCode = 409;
                    break;
                case ChunkedUploadError.TooLarge:
                    statusCode = 413;
                    break;
                default:
                    statusCode = 400;
                    break;
            }

            JsonObject error = new JsonObject();
            error.AddValue("error", ex.Error.ToString())
                 .AddValue("message", ex.Message);
            if (ex.CurrentOffset > 0)
            {
                error.AddValue("receivedBytes", ex.CurrentOffset);
            }
            ReturnJson(statusCode, error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task<JsonArray> Process()
        {
            JsonArray resultJson = new JsonArray();

            if (Request.Files.Count == 0)
            {
                return resultJson;
            }

            foreach (HttpFile file in Request.Files)
            {
                UploadFile uploadFile = new UploadFile();

                uploadFile.FileName = file.FileName;
                uploadFile.MimeType = file.ContentType;
                uploadFile.Length = file.ContentLength;

                // 修正MimeType
                uploadFile.FixMimeType(RunningContext);

                uploadFile.TemporaryFileId = Comb.NewComb();
                await file.SaveAsAsync(Kernel.TempDir.GetFilePath(uploadFile.TemporaryFileId));

                file.InputStream.Position = 0;
                uploadFile.Hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, file.InputStream);

                if (MimeTypeMapping.IsWebImage(uploadFile.MimeType))
                {
                    try
                    {
                        file.InputStream.Position = 0;
                        Image image = Image.Load(file.InputStream);
                        uploadFile.Width = image.Width;
                        uploadFile.Height = image.Height;
                    }
                    catch
                    {
                        // 忽略错误
                    }
                    finally
                    {
                        file.InputStream.Position = 0;
                    }
                }

                await OnUploadFileProcessed(uploadFile);
                resultJson.Add(JsonUtil.Serialize(Kernel, uploadFile));
            }
            return resultJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadFile"></param>
#pragma warning disable CS1998 // 异步方法缺少 "await" 运算符，将以同步方式运行
        protected virtual async Task OnUploadFileProcessed(UploadFile uploadFile)
#pragma warning restore CS1998 // 异步方法缺少 "await" 运算符，将以同步方式运行
        {
        }
    }
}

using Aliyun.OSS;
using Aliyun.OSS.Common;
using Ea.Data;
using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Aliyun.Oss
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AliyunOssFileStorage : AbstractFileStorage<AliyunOssFileDiskCustom>, IFileUrlAccess
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disk"></param>
        /// <param name="diskCustom"></param>
        public AliyunOssFileStorage(FileDisk disk, AliyunOssFileDiskCustom diskCustom) : base(disk, diskCustom)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsExternal => true;

        /// <summary>
        /// 支持异步保存：保存时只落本地暂存区，由系统任务异步上传
        /// </summary>
        public override bool IsAsyncSaveSupported => true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <param name="fileIndexData"></param>
        protected override void SaveFile(IRunningContext runningContext, FileIndex fileIndex, Edata fileIndexData)
        {
            OssClient client = DiskCustom.CreateClient();
            string key = GetKey(fileIndexData);
            client.PutObject(DiskCustom.BucketName, key, runningContext.Kernel.TempDir.GetFilePath(fileIndex.Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected async override Task<bool> EnsureAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            OssClient client = DiskCustom.CreateClient();
            string key = GetKey(fileIndexData);
            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            try
            {
                var putObjectResult = await Task.Factory.FromAsync(
                    // 调用 BeginPutObject，传入参数
                    (callback, state) => client.BeginPutObject(DiskCustom.BucketName, key, filePath, callback, state),
                    // 调用 EndPutObject，完成异步操作并获取结果
                    (asyncResult) => client.EndPutObject(asyncResult),
                    // 状态对象（可选，这里传null即可）
                    null
                );

                return true;
            }
            catch (OssException ex)
            {
                // 捕获OSS专属异常（如权限不足、Bucket不存在、文件过大等）
                Logger.Error($"OSS上传异常 - ErrorCode：{ex.ErrorCode}，Message：{ex.Message}，FileKey：{key}", ex);
                return false;
            }
            catch (IOException ex)
            {
                // 捕获文件流相关异常（如文件被占用、读取失败）
                Logger.Error($"本地文件读取异常：{ex.Message}，FilePath：{filePath}", ex);
                return false;
            }
            catch (Exception ex)
            {
                // 捕获通用异常，保证方法不崩溃
                Logger.Error($"文件上传至OSS失败：{ex.Message}，FileKey：{key}", ex);
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected override async Task<bool> EnsureLocalAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            OssClient client = DiskCustom.CreateClient();
            string key = GetKey(fileIndexData);
            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            if (File.Exists(filePath))
            {
                return true;
            }

            try
            {
                // 将APM模式的BeginGetObject/EndGetObject封装为可await的Task
                OssObject ossObject = await Task.Factory.FromAsync(
                    // 第一步：调用BeginGetObject启动异步下载
                    (callback, state) => client.BeginGetObject(DiskCustom.BucketName, key, callback, state),
                    // 第二步：调用EndGetObject完成异步操作，获取OssObject
                    (asyncResult) => client.EndGetObject(asyncResult),
                    // 状态对象（可选，这里传null）
                    null
                );

                // 3. 写入本地文件（和同步逻辑一致，using管理流）
                using (ossObject) // 释放OssObject资源
                using (var localFileStream = File.OpenWrite(filePath))
                using (var ossFileStream = ossObject.Content)
                {
                    await ossFileStream.CopyToAsync(localFileStream, 4096); // 异步拷贝流（.NET内置）
                }

                return true;
            }
            catch (OssException ex)
            {
                Logger.Error($"OSS异步下载异常 - ErrorCode：{ex.ErrorCode}，Message：{ex.Message}，Key：{key}", ex);
                return false;
            }
            catch (IOException ex)
            {
                Logger.Error($"本地文件写入异常：{ex.Message}，路径：{filePath}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异步下载失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected override bool IsExists(IRunningContext runningContext, Edata fileIndexData)
        {
            return fileIndexData.GetInt32(Spec.IsExistsBfield.EntityFieldName) > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        protected override void DeleteFile(IRunningContext runningContext, Edata fileIndexData)
        {
            OssClient client = DiskCustom.CreateClient();
            string key = GetKey(fileIndexData);
            client.DeleteObject(DiskCustom.BucketName, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public string GetUrl(IRunningContext runningContext, Comb fileIndexId, FileUrlOptions options)
        {
            Edata edata = GetFileIndexData(runningContext, fileIndexId);
            string key = GetKey(edata);
            if (DiskCustom.IsPublicRead)
            {
                if (options == null || !options.Download)
                {
                    if (!string.IsNullOrEmpty(DiskCustom.BindingDomain))
                    {
                        return DiskCustom.BindingDomain + "/" + key;
                    }
                    else
                    {
                        return DiskCustom.Domain + "/" + key;
                    }
                }
            }

            UrlCache cache = UrlCache.GetInstance(runningContext.Kernel);

            // 优先使用缓存
            if (cache.TryGet(fileIndexId, out string url))
            {
                return url;
            }

            OssClient client = DiskCustom.CreateClient();
            var request = new GeneratePresignedUriRequest(DiskCustom.BucketName, key, SignHttpMethod.Get);
            request.Expiration = DateTime.Now.AddMinutes(DiskCustom.ReadSignExpiry);
            if (options != null && options.Download)
            {
                string disposition;
                if (string.IsNullOrWhiteSpace(options.FileName))
                {
                    disposition = "attachment";
                }
                else
                {
                    disposition = $"attachment;filename={Uri.EscapeDataString(options.FileName)};filename*=UTF-8''{Uri.EscapeDataString(options.FileName)}";
                }
                request.AddQueryParam("response-content-disposition", disposition);
            }
            Uri uri = client.GeneratePresignedUri(request);

            url = uri.AbsoluteUri;
            cache.Set(fileIndexId, url, TimeSpan.FromMinutes(DiskCustom.ReadSignExpiry - 5));
            return url;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        private string GetKey(Edata fileIndexData)
        {
            string key = GetRelativeFilePath(fileIndexData);
            if (!String.IsNullOrEmpty(DiskCustom.RootDirectoryName))
            {
                key = Path.Combine(DiskCustom.RootDirectoryName, key);
            }
            return key.Replace(Path.DirectorySeparatorChar, '/');
        }
    }
}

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

using Ea.Collections;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.FileStoring;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Properties;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [Api(WebRequestMethod.GET, null, null)]
    [QueryString(PARAM_DATA_ID, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_File_FileGet_id))]
    [QueryString(PARAM_DATA_DOWNLOAD, typeof(bool), false, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_File_FileGet_download))]
    [GuidAttribute("c60a6d03-f9b0-4fa6-aa25-0e4d27639356")] //036d0ac6b0f9a64faa250e4d27639356
    sealed class FileGet: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 表文件数据ID
        /// </summary>
        public const string PARAM_DATA_ID = "id";
        /// <summary>
        /// Hash
        /// </summary>
        public const string PARAM_HASH = "hash";
        /// <summary>
        /// 是否强制下载
        /// </summary>
        public const string PARAM_DATA_DOWNLOAD = "download";
        /// <summary>
        /// 图片宽度
        /// </summary>
        public const string PARAM_WIDTH = "w";
        /// <summary>
        /// 图片高度
        /// </summary>
        public const string PARAM_HEIGHT = "h";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileData"></param>
        /// <param name="withIsland">带数据岛标识</param>
        /// <param name="isDownload">强制下载</param>
        /// <param name="local">采用本地地址（外部存储地址不固定，不方便引用）</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <returns></returns>
        public static IUrlBuilder CreateUrl(IRunningContext runningContext, Edata fileData, bool withIsland = false, bool isDownload = false, bool local = false, int width = 0, int height = 0)
        {
            BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);
            FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
            FileDiskCustom diskCustom = disk.GetCustom(runningContext);
            IFileStorage fileStorage = diskCustom.GetStorage(runningContext);
            Comb fileIndexId = fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntitySicite.LocalIdFieldName);

            if (local || fileData.Status == DataStatus.New || fileStorage is IFileStreamAccess
                || fileStorage.ShouldUseLocalCopy(runningContext, fileIndexId))
            {
                UrlBuilder urlBuilder = UrlBuilder.Create<FileGet>(runningContext.Kernel)
                    .Add(PARAM_DATA_ID, fileData.Id)
                    .Add(PARAM_HASH, fileData.GetString(bentityFileBentitySpec.HashBfield.EntityFieldName))
                    .AddIf(isDownload, PARAM_DATA_DOWNLOAD, isDownload);
                if (withIsland)
                {
                    urlBuilder.Add(WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName, runningContext.GetDataIsland().Id);
                }
                if (width > 0)
                {
                    urlBuilder.Add(PARAM_WIDTH, width);
                }
                if (height > 0)
                {
                    urlBuilder.Add(PARAM_HEIGHT, height);
                }
                return urlBuilder;
            }

            if (fileStorage is IFileUrlAccess fileUrlAccess)
            {
                return new SimpleUrlBuilder(fileUrlAccess.GetUrl(runningContext, fileIndexId, null));
            }

            throw new NotSupportedException(string.Format("\"{0}\" has not any Access interface.", fileStorage.GetType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="htmlA"></param>
        /// <param name="fileData"></param>
        /// <param name="isDownload"></param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <returns></returns>
        public static void SetHtmlA(AbstractHtmlA htmlA, Edata fileData, bool isDownload, int width = 0, int height = 0)
        {
            IRunningContext runningContext = htmlA.RunningContext;
            BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);
            FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
            FileDiskCustom diskCustom = disk.GetCustom(runningContext);
            IFileStorage fileStorage = diskCustom.GetStorage(runningContext);
            Comb fileIndexId = fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntitySicite.LocalIdFieldName);

            if (fileStorage is IFileStreamAccess || fileStorage.ShouldUseLocalCopy(runningContext, fileIndexId))
            {
                htmlA.SetResponder<FileGet>()
                        .AddParameter(PARAM_DATA_ID, fileData.Id)
                        .AddParameter(PARAM_HASH, fileData.GetString(bentityFileBentitySpec.HashBfield.EntityFieldName))
                        .AddParameter(PARAM_DATA_DOWNLOAD, isDownload);
                if (width > 0)
                {
                    htmlA.AddParameter(PARAM_WIDTH, width);
                }
                if (height > 0)
                {
                    htmlA.AddParameter(PARAM_HEIGHT, height);
                }
                return;
            }

            if (fileStorage is IFileUrlAccess fileUrlAccess)
            {
                FileUrlOptions fileUrlOptions = null;
                if (isDownload)
                {
                    fileUrlOptions = new FileUrlOptions(true, bentityFileBentitySpec.GetFileNameWithExtension(fileData));
                }

                htmlA.Href = fileUrlAccess.GetUrl(runningContext, fileIndexId, fileUrlOptions);
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
            DataKey hostKey = new DataKey(bentitySpec.Bentity.Entity.Sn, QueryString.Get<Comb>(PARAM_DATA_ID));
            Edata fileData;

            IDataIsland dataIsland = RunningContext.NullSafeGetDataIsland();
            if (dataIsland == null)
            {
                fileData = Inquiry.Get(RunningContext, hostKey);
            }
            else
            {
                // 从数据岛中获取
                fileData = new DataIslandInquiry(dataIsland).Get(RunningContext, hostKey);
            }

            if (fileData.Status == DataStatus.New)
            {
                // 新上传文件
                await ProcessTemporaryFile(bentitySpec, fileData);
                return;
            }

            string hash = fileData.GetString(bentitySpec.HashBfield.EntityFieldName);
            if (EnableETag(hash))
            {
                return;
            }

            Comb fileIndexId = fileData.GetComb(bentitySpec.IndexBfield.EntitySicite.LocalIdFieldName);
            int diskKey = fileData.GetInt32(bentitySpec.DiskBfield.EntityFieldName);

            IFileStorage fileStorage = Service<IFileDiskService>().Get(diskKey).GetCustom(RunningContext).GetStorage(RunningContext);
            IFileStreamAccess streamAccess = fileStorage as IFileStreamAccess;
            if (streamAccess == null)
            {
                // 外部存储尚未完成上传（远端对象还不存在）时，退回本地暂存副本，避免刚保存就 404
                if (fileStorage.ShouldUseLocalCopy(RunningContext, fileIndexId)
                    && ((IFileLocalStreamAccess)fileStorage).TryGetLocalReadStream(RunningContext, fileIndexId, out Stream localStream))
                {
                    FileTransfer localTransfer = new FileTransfer();
                    localTransfer.MimeType = fileData.GetString(bentitySpec.MimeTypeBfield.EntityFieldName);
                    localTransfer.FileName = bentitySpec.GetFileNameWithExtension(fileData);
                    localTransfer.ForceDownload = QueryString.Get(PARAM_DATA_DOWNLOAD, false);

                    try
                    {
                        using (localStream)
                        {
                            await localTransfer.TransferAsync(HttpContext, localStream);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Fail to transfer local file {localTransfer.FileName} (fileId = {fileIndexId} at disk {diskKey})", ex);
                        Return404($"Cannot find file {localTransfer.FileName}.");
                    }
                    return;
                }

                // 其他存储方式，尝试采用重定向
                if (fileStorage is IFileUrlAccess fileUrlAccess)
                {
                    HttpContext.Redirect(Kernel, fileUrlAccess.GetUrl(RunningContext, fileIndexId, null));
                    return;
                }

                Return404("请求的资源受限制，或请求的资源不能以本方式读取。");
                return;
            }

            int width = QueryString.Get<int>(PARAM_WIDTH, 0);
            int height = QueryString.Get<int>(PARAM_HEIGHT, 0);
            if (width > 0 && bentitySpec.GetWidth(fileData) <= width)
            {
                // 无需缩小
                width = 0;
            }
            if (height > 0 && bentitySpec.GetHeight(fileData) <= height)
            {
                // 无需缩小
                height = 0;
            }
            bool isThumb = width > 0 || height > 0;

            FileTransfer transfer = new FileTransfer();
            if (isThumb)
            {
                // 按缩略图的类型
                transfer.MimeType = MimeTypeMapping.WEBP;
            }
            else
            {
                transfer.MimeType = fileData.GetString(bentitySpec.MimeTypeBfield.EntityFieldName);
            }
            transfer.FileName = fileData.GetString(bentitySpec.NameBfield.EntityFieldName) + fileData.GetString(bentitySpec.ExtensionBfield.EntityFieldName);
            transfer.ForceDownload = QueryString.Get(PARAM_DATA_DOWNLOAD, false);

            RunningContext.TryReleaseActuators();
            try
            {
                using (Stream stream = streamAccess.GetReadStream(RunningContext, fileIndexId, hash, width, height))
                {
                    await transfer.TransferAsync(HttpContext, stream);
                }
            }
            catch(Exception ex) 
            {
                Logger.Warn($"Fail to transfer file {transfer.FileName} (fileId = {fileIndexId} at disk {diskKey})", ex);
                Return404($"Cannot find file {transfer.FileName}.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        private async Task ProcessTemporaryFile(BentityFileBentitySpec bentitySpec, Edata data)
        {
            string filePath = Kernel.TempDir.GetFilePath(data.GetComb(bentitySpec.IndexBfield.EntitySicite.LocalIdFieldName));
            FileTransfer transfer = new FileTransfer();
            transfer.MimeType = data.GetString(bentitySpec.MimeTypeBfield.EntityFieldName);
            transfer.FileName = data.GetString(bentitySpec.NameBfield.EntityFieldName) + data.GetString(bentitySpec.ExtensionBfield.EntityFieldName);
            transfer.ForceDownload = QueryString.Get(PARAM_DATA_DOWNLOAD, false);

            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    await transfer.TransferAsync(HttpContext, fs);
                }
            }
            catch (Exception ex)
            {
                Logger.Warn($"Fail to transfer file {transfer.FileName} (temporaryFilePath = {filePath}", ex);
                Return404($"Cannot find file {transfer.FileName}.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Collections;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.FileStoring;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Properties;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [Api(WebRequestMethod.Get, null, null)]
    [QueryString(PARAM_DATA_ID, typeof(Comb), true, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_File_FileGet_id))]
    [QueryString(PARAM_DATA_DOWNLOAD, typeof(bool), false, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_File_FileGet_download))]
    [GuidAttribute("c60a6d03-f9b0-4fa6-aa25-0e4d27639356")] //036d0ac6b0f9a64faa250e4d27639356
    sealed class FileGet: AbstractHttpHandler
    {
        /// <summary>
        /// 表文件数据ID
        /// </summary>
        public const string PARAM_DATA_ID = "id";
        /// <summary>
        /// 是否强制下载
        /// </summary>
        public const string PARAM_DATA_DOWNLOAD = "download";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileData"></param>
        /// <param name="isDownload"></param>
        /// <returns></returns>
        public static IUrlBuilder CreateUrl(IRunningContext runningContext, Edata fileData, bool isDownload = false)
        {
            return CreateUrl(runningContext, fileData, false, isDownload);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileData"></param>
        /// <param name="withIsland"></param>
        /// <param name="isDownload"></param>
        /// <returns></returns>
        public static IUrlBuilder CreateUrl(IRunningContext runningContext, Edata fileData, bool withIsland = false, bool isDownload = false)
        {
            BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);
            FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
            FileDiskCustom diskCustom = disk.GetCustom(runningContext);
            IFileStorage fileStorage = diskCustom.GetStorage(runningContext);

            if (fileStorage is IFileStreamAccess)
            {
                UrlBuilder urlBuilder = UrlBuilder.Create<FileGet>(runningContext.Kernel)
                    .Add(PARAM_DATA_ID, fileData.Id)
                    .AddIf(isDownload, PARAM_DATA_DOWNLOAD, isDownload);
                if (withIsland)
                {
                    urlBuilder.Add(WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName, runningContext.GetDataIsland().Id);
                }
                return urlBuilder;
            }

            if (fileStorage is IFileUrlAccess)
            {
                return new SimpleUrlBuilder(((IFileUrlAccess)fileStorage).GetUrl(runningContext, fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntityFieldName)));
            }

            throw new NotSupportedException(string.Format("\"{0}\" has not any Access interface.", fileStorage.GetType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="htmlA"></param>
        /// <param name="fileData"></param>
        /// <param name="isDownload"></param>
        /// <returns></returns>
        public static void SetHtmlA(AbstractHtmlA htmlA, Edata fileData, bool isDownload)
        {
            IRunningContext runningContext = htmlA.RunningContext;
            BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);
            FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
            FileDiskCustom diskCustom = disk.GetCustom(runningContext);
            IFileStorage fileStorage = diskCustom.GetStorage(runningContext);

            if (fileStorage is IFileStreamAccess)
            {
                htmlA.SetResponder<FileGet>()
                        .AddParameter(PARAM_DATA_ID, fileData.Id)
                        .AddParameter(PARAM_DATA_DOWNLOAD, isDownload);
                return;
            }

            if (fileStorage is IFileUrlAccess)
            {
                htmlA.Href = ((IFileUrlAccess)fileStorage).GetUrl(runningContext, fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntityFieldName));
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
            DataKey hostKey = new DataKey(bentityFileBentitySpec.Bentity.Entity.Sn, QueryString.Get<Comb>(PARAM_DATA_ID));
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
                ProcessTemporaryFile(bentityFileBentitySpec, fileData);
                return;
            }

            Comb fileIndexId = fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntityFieldName);
            int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);

            IFileStorage fileStorage = Service<IFileDiskService>().Get(diskKey).GetCustom(RunningContext).GetStorage(RunningContext);
            IFileStreamAccess streamAccess = fileStorage as IFileStreamAccess;
            if (streamAccess == null)
            {
                Return404("请求的资源受限制，或请求的资源不能以本方式读取。");
                return;
            }

            FileTransfer transfer = new FileTransfer();
            transfer.MimeType = fileData.GetString(bentityFileBentitySpec.MimeTypeBfield.EntityFieldName);
            transfer.FileName = fileData.GetString(bentityFileBentitySpec.NameBfield.EntityFieldName) + fileData.GetString(bentityFileBentitySpec.ExtensionBfield.EntityFieldName);
            transfer.ForceDownload = QueryString.Get(PARAM_DATA_DOWNLOAD, false);

            RunningContext.TryReleaseActuators();
            try
            {
                using (Stream stream = streamAccess.GetReadStream(RunningContext, fileIndexId))
                {
                    transfer.Transfer(HttpContext, stream);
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
        private void ProcessTemporaryFile(BentityFileBentitySpec bentitySpec, Edata data)
        {
            string filePath = Kernel.TempDir.GetFilePath(data.GetComb(bentitySpec.IndexBfield.EntityFieldName));
            FileTransfer transfer = new FileTransfer();
            transfer.MimeType = data.GetString(bentitySpec.MimeTypeBfield.EntityFieldName);
            transfer.FileName = data.GetString(bentitySpec.NameBfield.EntityFieldName) + data.GetString(bentitySpec.ExtensionBfield.EntityFieldName);
            transfer.ForceDownload = QueryString.Get(PARAM_DATA_DOWNLOAD, false);

            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    transfer.Transfer(HttpContext, fs);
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

using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Ea.Data;

namespace Ea.FileStoring
{
    /// <summary>
    /// 本地存储器
    /// </summary>
    [GuidAttribute("34d67403-5625-4517-836c-b65ac060c360")] //0374d63425561745836cb65ac060c360
    public sealed class LocalFileStorage : AbstractFileStorage<LocalFileDiskCustom>, IFileStreamAccess
    {
        /// <summary>
        /// 
        /// </summary>
        public const int BufferSizeMin = 1024;
        /// <summary>
        /// 
        /// </summary>
        public const int BufferSizeDefault = 4096;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disk"></param>
        /// <param name="diskCustom"></param>
        internal LocalFileStorage(FileDisk disk, LocalFileDiskCustom diskCustom) : base(disk, diskCustom)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsExternal => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileId"></param>
        /// <param name="hash"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        Stream IFileStreamAccess.GetReadStream(IRunningContext runningContext, Comb fileId, string hash, int width, int height)
        {
            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(GetFileIndexData(runningContext, fileId)));
            string extension = Path.GetExtension(filePath);
            if ((width > 0 || height > 0) && FileUtil.IsWebImage(extension))
            {
                // 图片缩小
                filePath = runningContext.Kernel.ThumbDir.EnsureGetThumb(hash, extension, width, height, () => File.ReadAllBytes(filePath));
            }
            return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, Math.Max(DiskCustom.BufferSize, BufferSizeMin));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <param name="fileIndexData"></param>
        protected override void SaveFile(IRunningContext runningContext, FileIndex fileIndex, Edata fileIndexData)
        {
            DateTime dateTime = fileIndexData.Id.GetDateTime();
            string fullDirectory = Path.Combine(BaseDirectory, GetRelativeDirectory(dateTime));
            Util.EnsureDirectory(fullDirectory, false);
            string filePath = Path.Combine(fullDirectory, GetFileName(fileIndex.Id, fileIndex.Extension));
            runningContext.Execute(new FileMoveCommand(runningContext.Kernel.TempDir.GetFilePath(fileIndex.Id), filePath));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected override async Task<bool> EnsureAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            return await new Task<bool>(() => false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected override bool IsExists(IRunningContext runningContext, Edata fileIndexData)
        {
            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            return File.Exists(filePath);
        }

        /// <summary>
        /// 确保本地文件已存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected override async Task<bool> EnsureLocalAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            return await new Task<bool>(() => true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        protected override void DeleteFile(IRunningContext runningContext, Edata fileIndexData)
        {
            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            string targetFilePath = runningContext.Kernel.TempDir.GetFilePath();
            runningContext.Execute(new FileMoveCommand(filePath, targetFilePath));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
        }
    }
}
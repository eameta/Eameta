using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.IO;
using System.Runtime.InteropServices;
using Ea.Data;

namespace Ea.FileStoring
{
    /// <summary>
    /// 本地存储器
    /// </summary>
    [GuidAttribute("34d67403-5625-4517-836c-b65ac060c360")] //0374d63425561745836cb65ac060c360
    public sealed class LocalFileStorage : AbstractFileStorage<LocalFileDiskCustom>, IFileStreamAccess
    {
        public const int BufferSizeMin = 1024;
        public const int BufferSizeDefault = 4096;
        private string baseDirectory;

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
        /// <param name="runningContext"></param>
        /// <param name="fileId"></param>
        /// <returns></returns>
        Stream IFileStreamAccess.GetReadStream(IRunningContext runningContext, Comb fileId)
        {
            string filePath = Path.Combine(baseDirectory, GetRelativeFilePath(GetFileIndexData(runningContext, fileId)));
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
            string fullDirectory = Path.Combine(baseDirectory, GetRelativeDirectory(dateTime));
            Util.EnsureDirectory(fullDirectory, false);
            string filePath = Path.Combine(fullDirectory, GetFileName(fileIndex.Id, fileIndex.Extension));
            runningContext.Execute(new FileMoveCommand(runningContext.Kernel.TempDir.GetFilePath(fileIndex.Id), filePath));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        protected override void DeleteFile(IRunningContext runningContext, Edata fileIndexData)
        {
            string filePath = Path.Combine(baseDirectory, GetRelativeFilePath(fileIndexData));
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

            baseDirectory = FileStoringConfigurationSection.GetCurrent() == null ? FileStoringConfigurationSection.DEFAULT_DIRECTORY : FileStoringConfigurationSection.GetCurrent().Directory;
            if (!Path.IsPathRooted(baseDirectory))
            {
                baseDirectory = Path.Combine(Util.GetConfigDirectory(), baseDirectory);
            }
            baseDirectory = Path.Combine(baseDirectory, Plain.Serialize(Disk.Key));
        }
    }
}
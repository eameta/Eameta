using Ea.Data;
using Ea.Expressive;
using System;
using System.IO;

namespace Ea.FileStoring
{
    /// <summary>
    /// 存储器基类
    /// </summary>
    public abstract class AbstractFileStorage<T> : IFileStorage where T: FileDiskCustom
    {
        /// <summary>
        /// 存储器基类
        /// </summary>
        /// <param name="disk"></param>
        /// <param name="diskCustom"></param>
        protected AbstractFileStorage(FileDisk disk, T diskCustom)
        {
            ArgumentValidation.CheckNull(nameof(disk), disk);
            ArgumentValidation.CheckNull(nameof(diskCustom), diskCustom);
            Disk = disk;
            DiskCustom = diskCustom;
        }

        /// <summary>
        /// 
        /// </summary>
        public FileIndexBentitySpec Spec
        {
            get;
            private set;
        }
        
        /// <summary>
        /// 
        /// </summary>
        public FileDisk Disk
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public T DiskCustom
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <returns></returns>
        FileIndex IFileStorage.Save(IRunningContext runningContext, FileIndex fileIndex)
        {
            return Save(runningContext, fileIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <returns></returns>
        protected virtual FileIndex Save(IRunningContext runningContext, FileIndex fileIndex)
        {
            FileIndex existedFileIndex;
            if (TryGet(runningContext, fileIndex, out existedFileIndex))
            {
                // 相同内容的索引已存在，不执行任何动作，直接返回已存在的索引
                return existedFileIndex;
            }

            Edata data = new Edata(Spec.Bentity.Entity);
            data.SetId(fileIndex.Id);
            data[Spec.DiskBfield.EntityFieldName] = Disk.Key;
            data[Spec.HashBfield.EntityFieldName] = fileIndex.Hash;
            data[Spec.SizeBfield.EntityFieldName] = fileIndex.Size;
            data[Spec.ExtensionBfield.EntityFieldName] = fileIndex.Extension;
            runningContext.Actuator<IDao>().Save(data);

            SaveFile(runningContext, fileIndex, data);

            return fileIndex;
        }

        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <param name="fileIndexData"></param>
        protected abstract void SaveFile(IRunningContext runningContext, FileIndex fileIndex, Edata fileIndexData);

        #region 删除

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        void IFileStorage.Delete(IRunningContext runningContext, Comb fileIndexId)
        {
            Delete(runningContext, fileIndexId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        protected virtual void Delete(IRunningContext runningContext, Comb fileIndexId)
        {
            Edata fileIndexData;
            if (!TryGet(runningContext, fileIndexId, out fileIndexData))
            {
                return;
            }

            runningContext.Actuator<IDao>().Delete(new DataKey(Spec.Bentity.Entity.Sn, fileIndexId));
            DeleteFile(runningContext, fileIndexData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        protected abstract void DeleteFile(IRunningContext runningContext, Edata fileIndexData);

        #endregion

        /// <summary>
        /// 是否存在内容相同的文件，已存在时同时返回已存在的文件索引
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <param name="existedFileIndex"></param>
        /// <returns></returns>
        protected bool TryGet(IRunningContext runningContext, FileIndex fileIndex, out FileIndex existedFileIndex)
        {
            Edata existed = runningContext.Actuator<IDao>().CreateCriteria(Spec.EntityName)
                .Add(VariableExpression.Eq(Spec.HashBfield.EntityFieldName, fileIndex.Hash))
                .Add(VariableExpression.Eq(Spec.DiskBfield.EntityFieldName, Disk.Key))
                .Add(VariableExpression.Eq(Spec.SizeBfield.EntityFieldName, fileIndex.Size))
                .Add(VariableExpression.Eq(Spec.ExtensionBfield.EntityFieldName, fileIndex.Extension))
                .First();

            if (existed == null)
            {
                existedFileIndex = null;
                return false;
            }

            existedFileIndex = new FileIndex(existed.Id, existed.GetString(Spec.HashBfield.EntityFieldName), existed.GetInt64(Spec.SizeBfield.EntityFieldName), existed.GetString(Spec.ExtensionBfield.EntityFieldName));
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected bool TryGet(IRunningContext runningContext, Comb fileIndexId, out Edata fileIndexData)
        {
            return Inquiry.TryGet(runningContext, Spec.EntityName, fileIndexId, out fileIndexData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IFileStorage.Initialize(IRunningContext runningContext)
        {
            Spec = BentitySpec.Get<FileIndexBentitySpec>(runningContext);
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
        }

        #region 帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        protected Edata GetFileIndexData(IRunningContext runningContext, Comb fileIndexId)
        {
            return Inquiry.Get(runningContext, Spec.EntityName, fileIndexId);
        }

        /// <summary>
        /// 获取文件的相对路径
        /// </summary>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected string GetRelativeFilePath(Edata fileIndexData)
        {
            return Path.Combine(GetRelativeDirectory(fileIndexData.Id.GetDateTime()), GetFileName(fileIndexData.Id, fileIndexData.GetString(Spec.ExtensionBfield.EntityFieldName)));
        }

        /// <summary>
        /// 获取文件的相对路径
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        protected string GetRelativeFilePath(Comb fileIndexId, string extension)
        {
            return Path.Combine(GetRelativeDirectory(fileIndexId.GetDateTime()), GetFileName(fileIndexId, extension));
        }

        /// <summary>
        /// 获取相对目录
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        protected static string GetRelativeDirectory(DateTime dateTime)
        {
            return Path.Combine(Path.Combine(dateTime.ToString("yyyy"), dateTime.ToString("MM")), dateTime.ToString("dd"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileIndexId"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        protected string GetFileName(Comb fileIndexId, string extension)
        {
            return string.Concat(fileIndexId, DiskCustom.IsHideExtension ? FileDisk.EXTENSION : extension);
        }

        #endregion
    }
}
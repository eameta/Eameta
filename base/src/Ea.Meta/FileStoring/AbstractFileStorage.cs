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

using Ea.Data;
using Ea.Expressive;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 存储器基类
    /// </summary>
    public abstract class AbstractFileStorage<T> : IFileStorage where T: FileDiskCustom
    {
        private string baseDirectory;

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
        /// 基本目录
        /// </summary>
        public string BaseDirectory => baseDirectory;

        /// <summary>
        /// 
        /// </summary>
        public abstract bool IsExternal
        {
            get;
        }

        #region 保存文件

        /// <summary>
        /// 保存文件索引，如何文件内容相同的索引已存在，则不执行任何动作，直接返回已存在的索引
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndex"></param>
        /// <returns></returns>
        FileIndex IFileStorage.Save(IRunningContext runningContext, FileIndex fileIndex)
        {
            return Save(runningContext, fileIndex);
        }

        /// <summary>
        /// 保存文件索引，如何文件内容相同的索引已存在，则不执行任何动作，直接返回已存在的索引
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
            data[Spec.RefCountBfield.EntityFieldName] = 1;
            data[Spec.SizeBfield.EntityFieldName] = fileIndex.Size;
            data[Spec.NameBfield.EntityFieldName] = fileIndex.Name;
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

        #endregion

        #region 确保文件已存储

        /// <summary>
        /// 确保文件已在外部存储
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        async Task<bool> IFileStorage.EnsureAsync(IRunningContext runningContext, Comb fileIndexId)
        {
            if (!TryGet(runningContext, fileIndexId, out Edata fileIndexData))
            {
                return true;
            }

            return await EnsureAsync(runningContext, fileIndexData);
        }

        /// <summary>
        /// 确保文件已在外部存储
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected virtual async Task<bool> EnsureAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            return await new Task<bool>(() => false);
        }

        #endregion

        #region 文件是否存在

        /// <summary>
        /// 文件是否存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        bool IFileStorage.IsExists(IRunningContext runningContext, Comb fileIndexId)
        {
            return IsExists(runningContext, fileIndexId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        protected virtual bool IsExists(IRunningContext runningContext, Comb fileIndexId)
        {
            if (!TryGet(runningContext, fileIndexId, out Edata fileIndexData))
            {
                return false;
            }

            return IsExists(runningContext, fileIndexData);
        }

        /// <summary>
        /// 文件是否存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected abstract bool IsExists(IRunningContext runningContext, Edata fileIndexData);

        #endregion

        #region 本地文件是否存在

        /// <summary>
        /// 本地文件是否存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        bool IFileStorage.IsExistsLocal(IRunningContext runningContext, Comb fileIndexId)
        {
            return IsExistsLocal(runningContext, fileIndexId);
        }

        /// <summary>
        /// 本地文件是否存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        private bool IsExistsLocal(IRunningContext runningContext, Comb fileIndexId)
        {
            if (!TryGet(runningContext, fileIndexId, out Edata fileIndexData))
            {
                return false;
            }

            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            return File.Exists(filePath);
        }

        #endregion

        #region 确保本地文件已存在

        /// <summary>
        /// 确保本地文件已存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        async Task<bool> IFileStorage.EnsureLocalAsync(IRunningContext runningContext, Comb fileIndexId)
        {
            if (!TryGet(runningContext, fileIndexId, out Edata fileIndexData))
            {
                return false;
            }

            string filePath = Path.Combine(BaseDirectory, GetRelativeFilePath(fileIndexData));
            if (File.Exists(filePath))
            {
                return true;
            }

            return await EnsureLocalAsync(runningContext, fileIndexData);
        }

        /// <summary>
        /// 确保本地文件已存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexData"></param>
        /// <returns></returns>
        protected virtual async Task<bool> EnsureLocalAsync(IRunningContext runningContext, Edata fileIndexData)
        {
            return await new Task<bool>(() => false);
        }

        #endregion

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

        #region 获取文件索引数据

        /// <summary>
        /// 获取文件索引数据，有数据岛时优先从数据岛获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        protected Edata GetFileIndexData(IRunningContext runningContext, Comb fileIndexId)
        {
            // 有数据岛时优先从数据岛获取
            if (runningContext.HasDataIsland())
            {
                if (new DataIslandInquiry(runningContext).TryGet(runningContext, new DataKey(Spec.Bentity.Entity.Sn, fileIndexId), false, out Edata data))
                {
                    return data;
                }
            }

            return Inquiry.Get(runningContext, Spec.EntityName, fileIndexId);
        }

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

            existedFileIndex = new FileIndex(existed.Id,
                existed.GetString(Spec.HashBfield.EntityFieldName),
                existed.GetInt64(Spec.SizeBfield.EntityFieldName),
                existed.GetString(Spec.NameBfield.EntityFieldName),
                existed.GetString(Spec.ExtensionBfield.EntityFieldName));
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

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IFileStorage.Initialize(IRunningContext runningContext)
        {
            Spec = BentitySpec.Get<FileIndexBentitySpec>(runningContext);

            baseDirectory = FileStoringConfigurationSection.GetCurrent() == null ? FileStoringConfigurationSection.DEFAULT_DIRECTORY : FileStoringConfigurationSection.GetCurrent().Directory;
            if (!Path.IsPathRooted(baseDirectory))
            {
                baseDirectory = Path.Combine(Util.GetConfigDirectory(), baseDirectory);
            }
            baseDirectory = Path.Combine(baseDirectory, Plain.Serialize(Disk.Key));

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
            return string.Concat(fileIndexId, extension);
        }

        #endregion
    }
}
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
using Ea.Data;
using Ea.Data.FileStoring;

namespace Ea.FileStoring
{
    /// <summary>
    /// 按文件字段读取文件内容
    /// </summary>
    internal static class FileContentReader
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 读取指定数据在某个文件字段上的全部文件内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="hostData">文件字段所在的数据</param>
        /// <param name="bfield">文件字段（单文件字段或文件列表字段）</param>
        /// <returns></returns>
        public static IReadOnlyList<FileContent> ReadAll(IRunningContext runningContext, Edata hostData, IFileBfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(hostData), hostData);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);

            BentityFileBentitySpec fileSpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            List<FileContent> contents = new List<FileContent>();

            if (bfield is AbstractFileBfield fileBfield)
            {
                // 单文件字段，值为表文件数据的标识
                Comb fileDataId = hostData.GetComb(fileBfield.EntityFieldName);
                if (!fileDataId.IsEmpty)
                {
                    Edata fileData = GetFileData(runningContext, fileSpec, fileDataId);
                    FileContent content = fileData == null ? null : Read(runningContext, fileSpec, fileData);
                    if (content != null)
                    {
                        contents.Add(content);
                    }
                }
            }
            else if (bfield is AbstractFileListBfield fileListBfield)
            {
                // 文件列表字段，按字段标识取全部表文件数据
                if (hostData.Status != DataStatus.New)
                {
                    foreach (Edata fileData in fileSpec.GetAll(runningContext, hostData.DataKey, fileListBfield.Id))
                    {
                        FileContent content = Read(runningContext, fileSpec, fileData);
                        if (content != null)
                        {
                            contents.Add(content);
                        }
                    }
                }
            }

            return contents;
        }

        /// <summary>
        /// 获取表文件数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileSpec"></param>
        /// <param name="fileDataId"></param>
        /// <returns></returns>
        private static Edata GetFileData(IRunningContext runningContext, BentityFileBentitySpec fileSpec, Comb fileDataId)
        {
            DataKey dataKey = new DataKey(fileSpec.Bentity.Entity.Sn, fileDataId);
            try
            {
                IDataIsland dataIsland = runningContext.NullSafeGetDataIsland();
                return dataIsland == null
                           ? Inquiry.Get(runningContext, dataKey)
                           : new DataIslandInquiry(dataIsland).Get(runningContext, dataKey);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Fail to get file data (fileId = {fileDataId}).", ex);
                return null;
            }
        }

        /// <summary>
        /// 读取单个表文件数据的内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileSpec"></param>
        /// <param name="fileData"></param>
        /// <returns></returns>
        private static FileContent Read(IRunningContext runningContext, BentityFileBentitySpec fileSpec, Edata fileData)
        {
            Comb fileIndexId = fileData.GetComb(fileSpec.IndexBfield.EntitySicite.LocalIdFieldName);
            if (fileIndexId.IsEmpty)
            {
                return null;
            }

            try
            {
                byte[] data;
                if (fileData.Status == DataStatus.New)
                {
                    // 新上传、尚未保存的文件
                    string filePath = runningContext.Kernel.TempDir.GetFilePath(fileIndexId);
                    if (!File.Exists(filePath))
                    {
                        return null;
                    }
                    data = File.ReadAllBytes(filePath);
                }
                else
                {
                    int diskKey = fileData.GetInt32(fileSpec.DiskBfield.EntityFieldName);
                    IFileStorage fileStorage = runningContext.Service<IFileDiskService>().Get(diskKey).GetCustom(runningContext).GetStorage(runningContext);
                    if (fileStorage is IFileStreamAccess streamAccess)
                    {
                        string hash = fileData.GetString(fileSpec.HashBfield.EntityFieldName);
                        using (Stream stream = streamAccess.GetReadStream(runningContext, fileIndexId, hash))
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            stream.CopyTo(memoryStream);
                            data = memoryStream.ToArray();
                        }
                    }
                    else if (fileStorage.ShouldUseLocalCopy(runningContext, fileIndexId)
                             && ((IFileLocalStreamAccess)fileStorage).TryGetLocalReadStream(runningContext, fileIndexId, out Stream localStream))
                    {
                        // 外部存储尚未完成上传：退回本地暂存副本
                        using (localStream)
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            localStream.CopyTo(memoryStream);
                            data = memoryStream.ToArray();
                        }
                    }
                    else
                    {
                        Logger.Warn($"File storage \"{fileStorage?.GetType()}\" does not support stream access, file ignored (fileId = {fileIndexId}).");
                        return null;
                    }
                }

                string fileName = fileData.GetString(fileSpec.NameBfield.EntityFieldName) + fileData.GetString(fileSpec.ExtensionBfield.EntityFieldName);
                string mimeType = fileData.GetString(fileSpec.MimeTypeBfield.EntityFieldName);
                return new FileContent(fileName, mimeType, data);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Fail to read file content (fileId = {fileIndexId}).", ex);
                return null;
            }
        }
    }
}

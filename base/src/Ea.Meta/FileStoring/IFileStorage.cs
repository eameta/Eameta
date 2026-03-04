using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件存储器
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// 是否为外部存储
        /// </summary>
        bool IsExternal
        {
            get;
        }

        /// <summary>
        /// 保存文件，返回文件索引信息（对于外部存储来说，保存并不一定已完成外部存储）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="temporyFileIndex"></param>
        /// <returns></returns>
        FileIndex Save(IRunningContext runningContext, FileIndex temporyFileIndex);

        /// <summary>
        /// 确保文件已存储，未存储则执行存储
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns>文件是否已存储</returns>
        Task<bool> EnsureAsync(IRunningContext runningContext, Comb fileIndexId);

        /// <summary>
        /// 文件是否存在（外部存储是指是否已完成外部存储）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        bool IsExists(IRunningContext runningContext, Comb fileIndexId);

        /// <summary>
        /// 本地文件是否存在（有外部存储时，被本地文件可能被删除以减少磁盘占用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns></returns>
        bool IsExistsLocal(IRunningContext runningContext, Comb fileIndexId);

        /// <summary>
        /// 确保本地文件已存在，没有则从外部存储下载至本地
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <returns>文件是否已存储</returns>
        Task<bool> EnsureLocalAsync(IRunningContext runningContext, Comb fileIndexId);

        /// <summary>
        /// 删除指定标识的文件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        void Delete(IRunningContext runningContext, Comb fileIndexId);

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        void Initialize(IRunningContext runningContext);
    }
}

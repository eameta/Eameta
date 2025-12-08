using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件存储器
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// 保存文件，返回文件索引信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="temporyFileIndex"></param>
        /// <returns></returns>
        FileIndex Save(IRunningContext runningContext, FileIndex temporyFileIndex);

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

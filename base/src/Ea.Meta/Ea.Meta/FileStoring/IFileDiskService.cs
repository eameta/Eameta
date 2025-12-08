using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件区服务
    /// </summary>
    public interface IFileDiskService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        FileDisk Get(int key);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="fileDisk"></param>
        /// <returns></returns>
        bool TryGet(int key, out FileDisk fileDisk);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<FileDisk> FileDisks { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int GetNewKey();
    }
}

using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 文件或文件列表字段接口
    /// </summary>
    public interface IFileBfield
    {
        /// <summary>
        /// 文件区
        /// </summary>
        FileDisk FileDisk { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        long GetSupportFileMaxSize(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<string> GetSupportFileExtensions(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        bool CheckFileType(IRunningContext runningContext, string fileName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileSize"></param>
        /// <returns></returns>
        bool CheckFileSize(IRunningContext runningContext, long fileSize);

        /// <summary>
        /// 是否压缩图片
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IsCompressImage(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetImageWidthLimit(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetImageHeightLimit(IRunningContext runningContext);
    }
}

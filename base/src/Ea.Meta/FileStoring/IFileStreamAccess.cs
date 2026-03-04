using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFileStreamAccess
    {
        /// <summary>
        /// 获取读取文件流
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileIndexId"></param>
        /// <param name="hash">文件Hash值</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <returns></returns>
        Stream GetReadStream(IRunningContext runningContext, Comb fileIndexId, string hash, int width = 0, int height = 0);
    }
}

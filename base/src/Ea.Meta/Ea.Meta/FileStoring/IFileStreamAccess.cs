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
        /// <returns></returns>
        Stream GetReadStream(IRunningContext runningContext, Comb fileIndexId);
    }
}

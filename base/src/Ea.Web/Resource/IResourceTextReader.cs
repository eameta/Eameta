using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 文本资源读取接口（用于取代默认的资源读取）
    /// </summary>
    public interface IResourceTextReader: IResourceReader
    {
        /// <summary>
        /// 文本方式读取资源内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string ReadString(IRunningContext runningContext, WebResource webResource);
    }
}

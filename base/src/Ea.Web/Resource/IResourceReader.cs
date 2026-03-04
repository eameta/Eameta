using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 资源读取接口（用于取代默认的资源读取）
    /// </summary>
    public interface IResourceReader
    {
        /// <summary>
        /// 二进制方式读取资源内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        byte[] ReadBytes(IRunningContext runningContext, WebResource webResource);

        /// <summary>
        /// 获取戳记，用于判断内容是否发生变化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string GetStamp(IRunningContext runningContext, WebResource webResource);
    }
}

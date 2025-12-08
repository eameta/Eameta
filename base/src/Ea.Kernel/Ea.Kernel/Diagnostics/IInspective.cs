using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Diagnostics
{
    /// <summary>
    /// 视察信息提供接口
    /// </summary>
    public interface IInspective
    {
        /// <summary>
        /// 获取视察信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string Inspect(IRunningContext runningContext);
    }
}

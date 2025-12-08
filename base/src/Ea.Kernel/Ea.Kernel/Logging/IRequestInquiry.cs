using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Logging
{
    /// <summary>
    /// 当前请求日志查询接口
    /// </summary>
    public interface IRequestInquiry: ICommonLogInquiry
    {
        /// <summary>
        /// 获取指定请求id的日志
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        SimpleTableRow Get(IRunningContext runningContext, Comb traceId);
    }
}

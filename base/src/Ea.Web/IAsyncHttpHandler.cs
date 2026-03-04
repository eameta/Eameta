using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 异步Http处理器接口
    /// </summary>
    public interface IAsyncHttpHandler: IHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        Task ProcessRequestAsync(IRunningContext runningContext, HttpContext httpContext);
    }
}

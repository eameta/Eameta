using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public interface IHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        void ProcessRequest(IRunningContext runningContext, HttpContext httpContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        bool IsReusable
        {
            get;
        }
    }
}

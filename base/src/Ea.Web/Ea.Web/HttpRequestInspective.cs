using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class HttpRequestInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            HttpContext httpContext = HttpContext.PeepCurrent();
            if (httpContext == null)
            {
                return null;
            }

            return httpContext.Request.Inspect();
        }
    }
}

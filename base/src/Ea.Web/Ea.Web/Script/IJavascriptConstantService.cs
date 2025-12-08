using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript常量服务基类
    /// </summary>
    interface IJavascriptConstantService: IService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        string GetContent(IRunningContext runningContext, HttpRequest httpRequest);

        /// <summary>
        /// 
        /// </summary>
        string Hash
        {
            get;
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        string Error
        {
            get;
        }
    }
}

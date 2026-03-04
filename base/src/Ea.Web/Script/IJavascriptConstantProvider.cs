using System;
using System.Collections.Generic;
using System.Text;
using Ea.Json;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript脚本直接常量接口
    /// </summary>
    public interface IJavascriptConstantProvider : IJavascriptNamedObjectProvider
    {
        /// <summary>
        /// 创建常量内容项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        JsonDictionary Create(IRunningContext runningContext, HttpRequest httpRequest);
    }
}

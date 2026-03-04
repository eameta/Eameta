using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript脚本元数据型常量接口
    /// </summary>
    public interface IJavascriptMetaConstantProvider : IJavascriptConstantProvider
    {
        /// <summary>
        /// 获取Hash值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetHash(IRunningContext runningContext);
    }
}

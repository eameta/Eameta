using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript命名对象接口（用于描述脚本资源位置）
    /// </summary>
    public interface IJavascriptNamedObjectProvider
    {
        /// <summary>
        /// 对象的根变量路径（不包括根）
        /// </summary>
        string[] Names { get; }

        /// <summary>
        /// 依赖的所有服务类型
        /// </summary>
        Type[] ServiceTypes { get; }
    }
}

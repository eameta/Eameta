using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// 网络请求方法
    /// </summary>
    public enum WebRequestMethod
    {
        /// <summary>
        /// 请求指定的页面信息，并返回实体主体。
        /// </summary>
        Get,
        /// <summary>
        /// 只请求页面的首部。
        /// </summary>
        Head,
        /// <summary>
        /// 
        /// </summary>
        Post,
        /// <summary>
        /// 
        /// </summary>
        Put,
        /// <summary>
        /// 
        /// </summary>
        Delete
    }
}

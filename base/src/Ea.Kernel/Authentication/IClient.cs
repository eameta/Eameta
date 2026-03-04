using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 客户端接口
    /// </summary>
    public interface IClient
    {
        /// <summary>
        /// 客户端唯一标识
        /// </summary>
        string Key
        {
            get;
        }

        /// <summary>
        /// 获取客户端显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);

        /// <summary>
        /// IP地址
        /// </summary>
        IPAddress Ip { get; }

        /// <summary>
        /// 是否是本机
        /// </summary>
        bool IsLocal { get; }
    }
}

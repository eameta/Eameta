using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractClient: IClient
    {
        private string key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        protected AbstractClient(IPAddress ip, bool isLocal)
        {
            Ip = ip;
            IsLocal = isLocal;
        }

        /// <summary>
        /// 客户端唯一标识
        /// </summary>
        public string Key
        {
            get { return key ??= GetType().Name; }
        }

        /// <summary>
        /// 获取客户端显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? Key;
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress Ip
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLocal
        {
            get;
        }
    }
}

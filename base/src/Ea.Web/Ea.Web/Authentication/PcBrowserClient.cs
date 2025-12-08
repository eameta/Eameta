using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Ea.Authentication;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PcBrowserClient: AbstractClient
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <param name="isLocal"></param>
        public PcBrowserClient(IPAddress ipAddress, bool isLocal): base(ipAddress, isLocal)
        {
        }
    }
}

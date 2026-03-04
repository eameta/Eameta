using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 支持停止进程并跳转的页面基类
    /// </summary>
    internal abstract class AbstractHostStopAndJump: AbstractDoneAndJump
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="redirectUrl"></param>
        protected void Register(string redirectUrl)
        {
            Register(UrlBuilder.Create<HostStop>(Kernel).Add(HostStop.PARAM_AT, Process.GetCurrentProcess().StartTime.Ticks).ToAbsoluteUrl(RunningContext, Request), redirectUrl);
        }
    }
}

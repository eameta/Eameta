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
    /// 支持释放内核并跳转的页面基类
    /// </summary>
    internal abstract class AbstractKernelReleaseAndJump: AbstractDoneAndJump
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="redirectUrl"></param>
        /// <param name="renewEra"></param>
        protected void Register(string redirectUrl, bool renewEra)
        {
            Register(UrlBuilder.Create<KernelRelease>(Kernel)
                .Add(KernelRelease.PARAM_AT, Kernel.StartingTime.Ticks)
                .Add(KernelRelease.PARAM_RENEW_ERA, renewEra)
                .ToAbsoluteUrl(RunningContext, Request),
                redirectUrl);
        }
    }
}

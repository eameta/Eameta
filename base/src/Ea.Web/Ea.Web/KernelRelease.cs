using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Web.Mold;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 停止IHost(进程)，通常设置为自动开始，所以效果相当于重启。仅限于诊断身份调用，身份不符合时不执行任何动作。
    /// </summary>
    [DesignIgnoreAttribute]
    [QueryString(nameof(PARAM_AT), typeof(long), true)]
    [QueryString(nameof(PARAM_RENEW_ERA), typeof(bool), true)]
    [GuidAttribute("e9b49003-db8b-4384-bfb1-3fd53e26f675")] //0390b4e98bdb8443bfb13fd53e26f675
    internal sealed class KernelRelease : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_AT = "at";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_RENEW_ERA = "renewera";

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            long at = QueryString.Get<long>(PARAM_AT);
            if (at != Kernel.StartingTime.Ticks
                || !(Principal.Current.IsInRole(SystemRoles.Diagnosticians) || Program.IsDiagnosticians(Request.Client.Ip)))
            {
                // 时间对不上或身份不对，不执行
                // 除调用标准身份判断外，还调用额外的IP判断，因为初始访问时无法利用标准身份判断
                Return404("Operation Invalid!");
                return;
            }

            Kernel.Release(QueryString.Get<bool>(PARAM_RENEW_ERA));
            ReturnPlain(at.ToString());
        }
    }
}

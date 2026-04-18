// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
    /// 切换到Ea.Web.Update.dll，用于升级运行库时替换主程序使用。
    /// </summary>
    [DesignIgnoreAttribute]
    [QueryString(nameof(PARAM_AT), typeof(long), true)]
    [GuidAttribute("14b99003-9cd6-4a9e-b150-5ba12b7f25b0")] //0390b914d69c9e4ab1505ba12b7f25b0
    internal sealed class SwithToUpdate : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_AT = "at";

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            long at = QueryString.Get<long>(PARAM_AT);
            if (at != Process.GetCurrentProcess().StartTime.Ticks
                || !(Principal.Current.IsInRole(SystemRoles.Diagnosticians) || Program.IsDiagnosticians(Request.Client.Ip)))
            {
                // 时间对不上或身份不对，不执行
                // 除调用标准身份判断外，还调用额外的IP判断，因为初始访问时无法利用标准身份判断
                Return404("Operation Invalid!");
                return;
            }

            Program.SwitchToUpdate();
            ReturnPlain(at.ToString());
        }
    }
}

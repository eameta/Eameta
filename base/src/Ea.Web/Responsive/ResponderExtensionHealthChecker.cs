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

using Ea.Diagnostics;
using System.Collections.Generic;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
internal sealed class ResponderExtensionHealthChecker: AbstractHealthChecker
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="results"></param>
    protected override void Check(IRunningContext runningContext, List<HealthCheckResult> results)
    {
        Kernel kernel = runningContext.Kernel;
        foreach (ResponderMold mold in ResponderMold.GetManager(kernel).GetAll())
        {
            if (mold.IsSupportPresence)
            {
                foreach(Responder responder in mold.GetResponders(runningContext))
                {
                    ResponderExtension extension = responder.GetExtension(runningContext);
                    if (!responder.PresenceKey.TryGet(runningContext, out _))
                    {
                        results.Add(new HealthCheckResult()
                        {
                            Type = HealthCheckResultType.Danger,
                            MetaModel = extension,
                            Detail = $"页面未创建布局：{extension.Module.DisplayName.Get(runningContext)}/{mold.GetDisplayName(kernel)}/{extension.DisplayName.Get(runningContext)}"
                        });
                    }
                }
            }
        }
    }
}

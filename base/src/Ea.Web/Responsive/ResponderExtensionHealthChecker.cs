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

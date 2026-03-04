using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics;

/// <summary>
/// 
/// </summary>
public abstract class AbstractHealthChecker: IHealthChecker
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="results"></param>
    void IHealthChecker.Check(IRunningContext runningContext, List<HealthCheckResult> results)
    {
        Check(runningContext, results);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="results"></param>
    protected abstract void Check(IRunningContext runningContext, List<HealthCheckResult> results);
}

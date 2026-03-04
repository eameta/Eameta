using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics;

/// <summary>
/// 体检中心
/// </summary>
public sealed class HealthCenter
{
    private readonly IList<IHealthChecker> checkers;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    private HealthCenter(Kernel kernel)
    {
        checkers = new List<IHealthChecker>(kernel.Extension.CreateInstances<IHealthChecker>(AddinTypes.All)).AsReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="results"></param>
    /// <returns></returns>
    public HealthCheckResultType Check(IRunningContext runningContext, List<HealthCheckResult> results)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(results), results);

        foreach (IHealthChecker checker in checkers)
        {
            checker.Check(runningContext, results);
        }

        HealthCheckResultType resultType = HealthCheckResultType.Right;
        foreach(HealthCheckResult result in results)
        {
            if (result.Type == HealthCheckResultType.Danger)
            {
                resultType = HealthCheckResultType.Danger;
                break;
            }
            else if (result.Type == HealthCheckResultType.Warning)
            {
                resultType = HealthCheckResultType.Warning;
            }
        }

        return resultType;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public static HealthCenter GetInstance(Kernel kernel)
    {
        return kernel.ObjectPool.GetSingleton<HealthCenter>(() => new HealthCenter(kernel));
    }
}

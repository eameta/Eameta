using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics;

/// <summary>
/// 监控检查器
/// </summary>
public interface IHealthChecker
{
    /// <summary>
    /// 执行检查
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="results"></param>
    void Check(IRunningContext runningContext, List<HealthCheckResult> results);
}

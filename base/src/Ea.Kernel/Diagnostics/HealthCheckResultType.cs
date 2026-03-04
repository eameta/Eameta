using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics;

/// <summary>
/// 
/// </summary>
public enum HealthCheckResultType
{
    /// <summary>
    /// 正确
    /// </summary>
    Right,
    /// <summary>
    /// 警告
    /// </summary>
    Warning,
    /// <summary>
    /// 危险
    /// </summary>
    Danger
}

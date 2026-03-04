using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Diagnostics;

/// <summary>
/// 健康检查结果
/// </summary>
public sealed class HealthCheckResult
{
    /// <summary>
    /// 结果类型
    /// </summary>
    public HealthCheckResultType Type
    {
        get;
        set;
    }

    /// <summary>
    /// 详情
    /// </summary>
    public string Detail
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public IMetaModel MetaModel
    {
        get;
        set;
    }
}

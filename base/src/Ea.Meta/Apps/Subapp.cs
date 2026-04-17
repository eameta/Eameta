using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Apps;

/// <summary>
/// 子应用基类
/// </summary>
public abstract class Subapp: PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = @"Apps";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InternalInitialize(IRunningContext runningContext)
    {
        Initialize(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
    }
}

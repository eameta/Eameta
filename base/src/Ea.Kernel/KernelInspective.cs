using Ea.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 
/// </summary>
internal sealed class KernelInspective: IInspective
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public string Inspect(IRunningContext runningContext)
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"=== {nameof(Kernel.ObjectPool)}({runningContext.Kernel.ObjectPool.Count}) ===");
        foreach (string key in runningContext.Kernel.ObjectPool.GetKeys())
        {
            builder.AppendLine(key);
        }
        return builder.ToString();
    }
}

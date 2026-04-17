using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Data.AutoNumerical;

/// <summary>
/// 
/// </summary>
sealed class AutoNumberTriggerProvider : AbstractDataTriggerProvider
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
    {
        List<IDataTrigger> triggers = new List<IDataTrigger>();

        foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
        {
            foreach(AutoNumberBfield autoNumberBfield in bentity.GetFields<AutoNumberBfield>())
            {
                // 新增时分配编号
                triggers.Add(new AutoNumberAddingTrigger(autoNumberBfield));
                // 修改时如果编号为空，可以重新分配编号
                triggers.Add(new AutoNumberModifyingTrigger(autoNumberBfield));
            }
        }

        return triggers;
    }
}

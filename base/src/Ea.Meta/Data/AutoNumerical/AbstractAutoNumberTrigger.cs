using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Data.AutoNumerical;

/// <summary>
/// 
/// </summary>
public abstract class AbstractAutoNumberTrigger : AbstractDataTrigger
{
    private readonly AutoNumberBfield bfield;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dataStatus"></param>
    /// <param name="bfield"></param>
    protected AbstractAutoNumberTrigger(Comb id, AutoNumberBfield bfield, DataStatus dataStatus)
        : base(id, bfield.Parent.EntityName, dataStatus, bfield.EntityFieldBits, DataTriggerStage.Before)
    {
        this.bfield = bfield;
    }

    /// <summary>
    /// 触发
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    protected override void Trigger(IRunningContext runningContext, Edata data)
    {
        AutoNumber autoNumber = runningContext.Service<IAutoNumberService>().Get(EntityName, bfield.Name);
        
        if (DataStatus == DataStatus.New)
        {
            // 新增分配
            data[bfield.EntityFieldName] = autoNumber.Evaluate(runningContext, data);
        }
        else if (DataStatus == DataStatus.Existing && string.IsNullOrEmpty(data.GetString(bfield.EntityFieldName)))
        {
            // 修改重新分配
            data[bfield.EntityFieldName] = autoNumber.Evaluate(runningContext, data);
        }
    }
}

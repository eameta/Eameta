using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.AutoNumerical;

/// <summary>
/// 
/// </summary>
sealed class AutoNumberAddingTrigger : AbstractAutoNumberTrigger
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="bfield"></param>
    public AutoNumberAddingTrigger(AutoNumberBfield bfield)
        : base(Plain.DeserializeComb("039fc0ef93403c479cd486400ab3f717").Xor(bfield.Id), bfield, DataStatus.New)
    {
    }
}

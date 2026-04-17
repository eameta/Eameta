using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Listening;

namespace Ea.Data.AutoNumerical;

/// <summary>
/// 
/// </summary>
sealed class AutoNumberModifyingTrigger : AbstractAutoNumberTrigger
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="bfield"></param>
    public AutoNumberModifyingTrigger(AutoNumberBfield bfield)
        : base(Plain.DeserializeComb("039fc0f174844f4a93a98c9608a4a416").Xor(bfield.Id), bfield, DataStatus.Existing)
    {
    }
}

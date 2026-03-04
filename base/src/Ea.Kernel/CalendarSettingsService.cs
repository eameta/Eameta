using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ICalendarSettingsService))]
    sealed class CalendarSettingsService : AbstractSingletonMetaModelService<CalendarSettings>, ICalendarSettingsService
    {
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CalendarSettingsMetaModelProvider : AbstractSingletonMetaModelProvider<CalendarSettings, ICalendarSettingsService>
    {
        /// <summary>
        /// 
        /// </summary>
        public CalendarSettingsMetaModelProvider()
            : base(nameof(CalendarSettings))
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ObjectMultilingualText: MultilingualText
    {
        private readonly object value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ObjectMultilingualText(object value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return runningContext.Kernel.Resource.GetString(value, culture);
        }
    }
}

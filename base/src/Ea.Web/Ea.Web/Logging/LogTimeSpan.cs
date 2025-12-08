using System;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogTimeSpan : Control
    {
        private readonly HtmlText text;

        /// <summary>
        /// 
        /// </summary>
        public LogTimeSpan()
        {
            Controls.Add(text = new HtmlText());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            text.Value = Formatter.TimeSpan(new TimeSpan(row.Get<long>(LogPersistence.FIELD_TIME_SPAN)), TimeUnit.Microsecond, 0);
        }
    }
}
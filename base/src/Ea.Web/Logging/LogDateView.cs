using System;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogDateView : Control
    {
        private readonly HtmlText text;

        /// <summary>
        /// 
        /// </summary>
        public LogDateView()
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
            text.Value = Formatter.DateTime(new DateTime(row.Get<long>(CommonPersistence.FIELD_DATE)));
        }
    }
}
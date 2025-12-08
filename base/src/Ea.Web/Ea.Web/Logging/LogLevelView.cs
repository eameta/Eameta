using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogLevelView : Control
    {
        private readonly HtmlSpan span;

        /// <summary>
        /// 
        /// </summary>
        public LogLevelView()
        {
            Controls.Add(span = new HtmlSpan());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);

            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            int levelValue = row.Get<int>(LogPersistence.FIELD_LEVEL);
            LogLevel level = LogItem.GetLevel(levelValue);
            span.Content = GetString(level);

            switch (level)
            {
                case LogLevel.ERROR:
                case LogLevel.FATAL:
                    span.AddCss(BgCssName.BgDanger);
                    break;

                case LogLevel.WARN:
                    span.AddCss(BgCssName.BgWarning);
                    break;

                case LogLevel.INFO:
                    span.AddCss(BgCssName.BgInfo);
                    break;

                default:
                    span.AddCss(BgCssName.BgSecondary);
                    break;
            }
        }
    }
}
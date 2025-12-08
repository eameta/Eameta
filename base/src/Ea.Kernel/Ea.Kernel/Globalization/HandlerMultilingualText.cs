using System.Globalization;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HandlerMultilingualText: MultilingualText
    {
        private readonly Func<IRunningContext, string> handler;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        public HandlerMultilingualText(Func<IRunningContext, string> handler)
        {
            this.handler = handler;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return handler(runningContext);
        }
    }
}

using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PlainMultilingualText: MultilingualText
    {
        private readonly string text;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public PlainMultilingualText(string text)
        {
            this.text = text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return text;
        }
    }
}

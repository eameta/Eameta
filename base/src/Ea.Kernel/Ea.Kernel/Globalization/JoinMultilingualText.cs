using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JoinMultilingualText: MultilingualText
    {
        private readonly MultilingualText separator;
        private readonly MultilingualText[] segments;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="separator"></param>
        /// <param name="segments"></param>
        public JoinMultilingualText(MultilingualText separator, MultilingualText[] segments)
        {
            this.separator = separator;
            this.segments = segments;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            if (segments == null || segments.Length == 0)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach(MultilingualText segment in segments)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(separator.Get(runningContext, culture));
                }
                builder.Append(segment.Get(runningContext, culture));
            }

            return builder.ToString();
        }
    }
}

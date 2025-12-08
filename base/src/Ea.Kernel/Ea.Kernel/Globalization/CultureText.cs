using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CultureText
    {
        private readonly CultureInfo culture;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        public CultureText(CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            this.culture = culture;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="text"></param>
        public CultureText(CultureInfo culture, string text): this(culture)
        {
            Text = text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public CultureText(string text)
            : this(Thread.CurrentThread.CurrentUICulture, text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo Culture
        {
            get { return culture; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get;
            set;
        }
    }
}

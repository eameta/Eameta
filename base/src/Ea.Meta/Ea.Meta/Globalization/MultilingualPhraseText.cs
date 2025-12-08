using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8d389d03-0be8-498f-9889-b26f673dd245")] //039d388de80b8f499889b26f673dd245
    public sealed class MultilingualPhraseText : AbstractText
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            if (runningContext.Service<IMultilingualPhraseService>().TryGet(Id, out MultilingualPhrase phrase))
            {
                return phrase.DisplayName.Get(runningContext, culture);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesignPrompt(IRunningContext runningContext)
        {
            return InnerGet(runningContext, Thread.CurrentThread.CurrentUICulture);
        }
    }
}

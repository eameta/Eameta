using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CultureTextCollection: IEnumerable<CultureText>
    {
        private readonly Dictionary<CultureInfo, CultureText> dictionary = new Dictionary<CultureInfo,CultureText>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cultureText"></param>
        public void Set(CultureText cultureText)
        {
            ArgumentValidation.CheckNull(nameof(cultureText), cultureText);
            dictionary[cultureText.Culture] = cultureText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="cultureText"></param>
        /// <returns></returns>
        public bool TryGet(CultureInfo culture, out CultureText cultureText)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            return dictionary.TryGetValue(culture, out cultureText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<CultureText> IEnumerable<CultureText>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}

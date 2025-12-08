using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JavascriptLang
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly JavascriptLang Empty = new JavascriptLang(CultureInfo.InvariantCulture, String.Empty, String.Empty, null);

        private readonly CultureInfo culture;
        private readonly string content;
        private readonly string hash;
        private readonly string error;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="content"></param>
        /// <param name="hash"></param>
        /// <param name="error"></param>
        internal JavascriptLang(CultureInfo culture, string content, string hash, string error)
        {
            this.culture = culture;
            this.content = content;
            this.hash = hash;
            this.error = error;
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
        public string Content
        {
            get { return content; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error
        {
            get { return error; }
        }
    }
}

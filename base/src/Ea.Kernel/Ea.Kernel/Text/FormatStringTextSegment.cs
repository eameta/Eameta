using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FormatStringTextSegment : FormatStringSegment
    {
        private readonly string text;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public FormatStringTextSegment(string text)
        {
            this.text = text;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get { return text; }
        }
    }
}

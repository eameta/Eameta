using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class StringExpressionDisplayText: ExpressionDisplayText
    {
        private readonly string value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public StringExpressionDisplayText(string value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get { return value; }
        }
    }
}

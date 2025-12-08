using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CombExpressionDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal CombExpressionDisplayText(Comb value)
        {
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Value
        {
            get;
            private set;
        }
    }
}

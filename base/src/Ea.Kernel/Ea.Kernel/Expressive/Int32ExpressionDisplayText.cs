using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32ExpressionDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal Int32ExpressionDisplayText(Int32Expression expression)
        {
            Expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public Int32Expression Expression
        {
            get;
            private set;
        }
    }
}

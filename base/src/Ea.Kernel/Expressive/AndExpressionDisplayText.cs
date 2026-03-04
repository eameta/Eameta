using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AndExpressionDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        private AndExpressionDisplayText(AndExpression expression)
        {
            Expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public AndExpression Expression
        {
            get;
        }
    }
}

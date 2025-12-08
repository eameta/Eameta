using Ea.Expressive;
using Ea.Operational;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CheckOperationExpressionDisplayText : ExpressionDisplayText
    {
        private readonly CheckOperationExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal CheckOperationExpressionDisplayText(CheckOperationExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public CheckOperationExpression Expression
        {
            get { return expression; }
        }
    }
}

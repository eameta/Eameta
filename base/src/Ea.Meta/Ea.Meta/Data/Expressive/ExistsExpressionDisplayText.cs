using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExistsExpressionDisplayText: ExpressionDisplayText
    {
        private readonly ExistsExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal ExistsExpressionDisplayText(ExistsExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExistsExpression Expression
        {
            get { return expression; }
        }
    }
}

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CheckPurviewPointExpressionDisplayText : ExpressionDisplayText
    {
        private readonly CheckPurviewPointExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal CheckPurviewPointExpressionDisplayText(CheckPurviewPointExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public CheckPurviewPointExpression Expression
        {
            get { return expression; }
        }
    }
}

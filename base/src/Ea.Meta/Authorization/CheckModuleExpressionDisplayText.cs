using Ea.Expressive;
using Ea.Operational;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CheckModuleExpressionDisplayText : ExpressionDisplayText
    {
        private readonly CheckModuleExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal CheckModuleExpressionDisplayText(CheckModuleExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public CheckModuleExpression Expression
        {
            get { return expression; }
        }
    }
}

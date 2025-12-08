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
    public sealed class CheckAnySystemRolesExpressionDisplayText : ExpressionDisplayText
    {
        private readonly CheckAnySystemRolesExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal CheckAnySystemRolesExpressionDisplayText(CheckAnySystemRolesExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public CheckAnySystemRolesExpression Expression
        {
            get { return expression; }
        }
    }
}

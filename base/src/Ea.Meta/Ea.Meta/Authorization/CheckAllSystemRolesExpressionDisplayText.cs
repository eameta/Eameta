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
    public sealed class CheckAllSystemRolesExpressionDisplayText : ExpressionDisplayText
    {
        private readonly CheckAllSystemRolesExpression expression;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        internal CheckAllSystemRolesExpressionDisplayText(CheckAllSystemRolesExpression expression)
        {
            this.expression = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public CheckAllSystemRolesExpression Expression
        {
            get { return expression; }
        }
    }
}

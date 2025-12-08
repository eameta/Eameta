using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ArithmeticExpressionOperatorDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumOperator"></param>
        /// <param name="operator"></param>
        internal ArithmeticExpressionOperatorDisplayText(ArithmeticOperator enumOperator, string @operator)
        {
            EnumOperator = enumOperator;
            Operator = @operator;
        }

        /// <summary>
        /// 
        /// </summary>
        public ArithmeticOperator EnumOperator
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Operator
        {
            get;
        }
    }
}

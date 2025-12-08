using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LogicalExpressionOperatorDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText And = new LogicalExpressionOperatorDisplayText(LogicalOperator.And);

        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText Or = new LogicalExpressionOperatorDisplayText(LogicalOperator.Or);

        /// <summary>
        /// 
        /// </summary>
        public static readonly LogicalExpressionOperatorDisplayText Not = new LogicalExpressionOperatorDisplayText(LogicalOperator.Not);

        private readonly LogicalOperator _operator;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operator"></param>
        private LogicalExpressionOperatorDisplayText(LogicalOperator @operator)
        {
            _operator = @operator;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogicalOperator Operator
        {
            get { return _operator; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MultipleExpression : ArithmeticExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "*";

        /// <summary>
        /// 
        /// </summary>
        internal MultipleExpression()
        {
        }
                
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public MultipleExpression( Expression left, Expression right )
            : base( left, right )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Operator
        {
            get { return OPERATOR; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override ArithmeticOperator EnumOperator => ArithmeticOperator.Multiple;

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Third; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new MultipleExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runnningContext"></param>
        /// <param name="resultType"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected override object Evaluate(IRunningContext runnningContext, Type resultType, object leftValue, object rightValue)
        {
            return Convert.ChangeType(Convert.ToDecimal(leftValue) * Convert.ToDecimal(rightValue), resultType);
        }
    }
}
